namespace Server.Callbacks.Events;

public sealed class CallbackMetadataEvent(CallbackMetadata metadata,  uint listenerId) : CallbackDomainEvent
{
    public override CallbackType Type => CallbackType.Metadata;
    public uint ListenerId { get; set; } = listenerId;
    public override object Data { get; } = metadata;
}
