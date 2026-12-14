using System.Collections.Generic;
using Client.Sessions.Models;
using Client.Tasks.Models;

namespace Client.Sessions.Services;

public interface ICommandContext : ICommandOutput
{
    uint BeaconId { get; }
    CommandModel Command { get; }
    IAsyncEnumerable<TaskOutputModel> ExecuteTask(uint beaconId, uint commandId, byte[]? data = null);
}
