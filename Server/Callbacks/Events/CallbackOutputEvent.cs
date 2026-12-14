namespace Server.Callbacks.Events;

public sealed class CallbackOutputEvent(CallbackOutput output) : CallbackDomainEvent
{
    public override CallbackType Type => CallbackType.Output;
    public override object Data { get; } = output;
}

