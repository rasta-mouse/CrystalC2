namespace Client.Tasks.Models;

public sealed class TaskOutputModel
{
    public uint TaskId { get; set; }
    public uint CommandId { get; set; }
    public TaskStatus Status { get; set; }
    public byte[]? Output { get; set; }
}

public enum TaskStatus
{
    Unknown,
    Error,
    Pending,
    Tasked,
    Cancelled,
    Output,
    Complete
}
