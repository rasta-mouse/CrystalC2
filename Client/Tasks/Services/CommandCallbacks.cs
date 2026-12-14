using System;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using Client.Sessions.Services;
using TaskStatus = Client.Tasks.Models.TaskStatus;

namespace Client.Tasks.Services;

public static class CommandCallbacks
{
    public const uint ExitCommandId = 1;
    public const uint SleepCommandId = 2;
    
    public static async Task ExitCallback(string[] args, ICommandContext ctx)
    {
        ctx.BeaconInfo($"Tasked Beacon to exit");
        
        await foreach (var ev in ctx.ExecuteTask(ctx.BeaconId, ExitCommandId))
        {
            switch (ev.Status)
            {
                case TaskStatus.Complete:
                {
                    ctx.BeaconSuccess("RIP Beacon");
                    break;
                }
                
                case TaskStatus.Unknown:
                case TaskStatus.Error:
                case TaskStatus.Cancelled:
                case TaskStatus.Output:
                default:
                    break;
            }
        }
    }

    public static async Task SleepCallback(string[] args, ICommandContext ctx)
    {
        // print the command
        ctx.BeaconInfo($"Tasked Beacon to run: sleep {string.Join(' ', args)}");
        
        if (args.Length < 1)
        {
            ctx.BeaconWarn($"usage: {ctx.Command.Usage}");
            return;
        }
        
        if (!int.TryParse(args[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var interval))
        {
            ctx.BeaconWarn("interval must be an integer");
            return;
        }

        await using var packer = new BufferPacker()
            .Int(interval * 1000); // to ms
        
        if (args.Length > 1)
        {
            if (!int.TryParse(args[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var jitter))
            {
                ctx.Text("jitter must be an integer");
                return;
            }

            packer.Int(jitter);
        }

        await foreach (var ev in ctx.ExecuteTask(ctx.BeaconId, SleepCommandId, packer.ToArray()))
        {
            switch (ev.Status)
            {
                case TaskStatus.Complete:
                {
                    ctx.BeaconSuccess($"Task {ev.TaskId} complete");
                    break;
                }
                
                case TaskStatus.Unknown:
                case TaskStatus.Error:
                case TaskStatus.Cancelled:
                case TaskStatus.Output:
                default:
                    break;
            }
        }
    }
}
