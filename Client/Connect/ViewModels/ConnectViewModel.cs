using System.Reactive;
using Client.Core;
using ReactiveUI;

namespace Client.Connect.ViewModels;

public sealed record ConnectResult(string User, string Host, int Port);

public sealed class ConnectViewModel : DialogViewModel<ConnectResult>
{
    public string User
    {
        get;
        set => this.RaiseAndSetIfChanged(ref field, value);
    } = "neo";

    public string Host
    {
        get;
        set => this.RaiseAndSetIfChanged(ref field, value);
    } = "localhost";

    public decimal Port
    {
        get;
        set => this.RaiseAndSetIfChanged(ref field, value);
    } = 50050;

    public ReactiveCommand<Unit, Unit> ConnectCommand { get; }

    public ConnectViewModel()
    {
        ConnectCommand = ReactiveCommand.Create(ConnectToServer);
    }

    private void ConnectToServer()
    {
        if (string.IsNullOrEmpty(User))
            return;

        if (string.IsNullOrEmpty(Host))
            return;

        Close(new ConnectResult(User, Host, (int)Port));
    }
}
