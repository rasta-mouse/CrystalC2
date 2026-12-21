using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;

namespace Server.Listeners.Services;

public sealed class ListenerInstance
{
    public uint Id { get; }
    public ushort BindPort { get; }

    private readonly IServiceScopeFactory _factory;

    public ListenerInstance(
        uint listenerId,
        ushort bindPort,
        IServiceScopeFactory factory)
    {
        Id = listenerId;
        BindPort = bindPort;
        
        _factory = factory;
    }
    
    private CancellationTokenSource _cts;
    private readonly SemaphoreSlim _gate = new(0, 1);
    
    public void Start()
    {
        var ep = new IPEndPoint(IPAddress.Any, BindPort);
        var listener = new TcpListener(ep);
        listener.Start();

        _cts = new CancellationTokenSource();

        Task.Run(() => Run(listener));
    }

    private void Run(TcpListener listener)
    {
        while (!_cts.IsCancellationRequested)
        {
            listener.BeginAcceptTcpClient(ClientConnected, listener);
            _gate.Wait();
        }
        
        listener.Stop();
        _cts.Dispose();
    }

    private async void ClientConnected(IAsyncResult ar)
    {
        try
        {
            if (ar.AsyncState is not TcpListener listener)
                return;

            var client = listener.EndAcceptTcpClient(ar);
            _gate.Release();

            await HandleClient(client);
        }
        catch
        {
            // pokemon
        }
    }

    private async Task HandleClient(TcpClient client)
    {
        var ns = client.GetStream();

        try
        {
            while (client.Connected)
            {
                // read inbound data
                var bType = new byte[4];
                await ns.ReadExactlyAsync(bType, 0, 4);

                var bLen = new byte[4];
                await ns.ReadExactlyAsync(bLen, 0, 4);

                var len = BinaryPrimitives.ReadInt32LittleEndian(bLen);

                var data = new byte[len];
                await ns.ReadExactlyAsync(data, 0, len);

                // mash it all together
                var buffer = new byte[len + 8];
                Buffer.BlockCopy(bType, 0, buffer, 0, 4);
                Buffer.BlockCopy(bLen, 0, buffer, 4, 4);
                Buffer.BlockCopy(data, 0, buffer, 8, len);

                // yeet it
                await using var scope = _factory.CreateAsyncScope();
                var bridge = scope.ServiceProvider.GetRequiredService<C2Bridge>();

                var downstream = await bridge.HandleInboundData(Id, buffer);

                // write length
                BinaryPrimitives.WriteInt32LittleEndian(bLen, downstream.Length);
                await ns.WriteAsync(bLen);

                // write data
                await ns.WriteAsync(downstream);
            }
        }
        finally
        {
            client.Dispose();
        }
    }

    public void Stop()
    {
        _cts.Cancel();
        _gate.Release();
        _gate.Dispose();
    }
}
