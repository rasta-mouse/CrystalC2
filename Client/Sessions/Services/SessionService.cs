using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Client.Sessions.Models;
using CrystalC2.Sessions.Services;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace Client.Sessions.Services;

public sealed class SessionService(CallInvoker invoker)
{
    private readonly SessionProtoService.SessionProtoServiceClient _client = new(invoker);
    
    public event Action<SessionModel>? NewSession;
    public event Action<SessionModel>? SessionCheckedIn;
    public event Action<SessionModel>? SessionStatusChanged;
    public event Action<SessionModel>? SessionRemoved;

    public async IAsyncEnumerable<SessionModel> ListSessions()
    {
        using var call = _client.ListSessions(new Empty());                                                                                                                                                                                                                              
                                                                                                                                                                                                                                                                                                                   
        await foreach (var info in call.ResponseStream.ReadAllAsync())                                                                                                                                                                                                                                             
            yield return ToModel(info);
    }

    public async Task StreamEvents()
    {
        using var call = _client.StreamEvents(new Empty());

        await foreach (var ev in call.ResponseStream.ReadAllAsync())
        {
            switch (ev.Type)
            {
                case SessionEventType.SessionEventNew:
                {
                    NewSession?.Invoke(ToModel(ev.Session));
                    break;
                }
                
                case SessionEventType.SessionEventCheckin:
                {
                    SessionCheckedIn?.Invoke(ToModel(ev.Session));
                    break;
                }
                
                case SessionEventType.SessionEventStatusChanged:
                {
                    SessionStatusChanged?.Invoke(ToModel(ev.Session));
                    break;
                }

                case SessionEventType.SessionEventRemoved:
                {
                    SessionRemoved?.Invoke(ToModel(ev.Session));
                    break;
                }
                
                default:
                case SessionEventType.SessionEventUnknown:
                    break;
            }
        }
    }

    public async Task RemoveSession(SessionModel session)
    {
        var req = new RemoveSessionRequest { SessionId = session.SessionId};
        _ = await _client.RemoveSessionAsync(req);
    }

    public async Task RemoveSession(uint sessionId)
    {
        var req = new RemoveSessionRequest { SessionId = sessionId };
        _ = await _client.RemoveSessionAsync(req);
    }
    
    private static SessionModel ToModel(BeaconSession info)
    {
        return new SessionModel
        {
            ListenerId = info.ListenerId,
            SessionId = info.SessionId,
            User = info.Username,
            Host = info.Hostname,
            Process = info.Process,
            ProcessId = info.ProcessId,
            Flags = (Flags)info.Flags,
            Sleep = info.Sleep,
            Jitter = info.Jitter,
            FirstSeen = info.FirstSeen.ToDateTimeOffset(),
            LastSeen = info.LastSeen.ToDateTimeOffset(),
            Health = (Health)info.Health
        };
    }
}
