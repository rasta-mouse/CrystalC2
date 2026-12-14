using System.Collections.Generic;
using Client.Tasks.Models;
using CrystalC2.Tasks.Services;
using Google.Protobuf;
using Grpc.Core;

namespace Client.Tasks.Services;

public sealed class TaskService(CallInvoker invoker)
{
    private readonly TaskProtoService.TaskProtoServiceClient _client = new(invoker);
    
    public async IAsyncEnumerable<TaskOutputModel> ExecuteTask(uint beaconId, uint commandId, byte[]? data = null)
    {
        var req = new TaskRequest
        {
            BeaconId = beaconId,
            CommandId = commandId
        };
        
        if (data is not null)
            req.TaskData = ByteString.CopyFrom(data);

        using var call = _client.StreamTask(req);

        await foreach (var ev in call.ResponseStream.ReadAllAsync())
            yield return ToModel(ev);
    }

    private static TaskOutputModel ToModel(TaskEvent ev)
    {
        var model = new TaskOutputModel
        {
            TaskId = ev.Info.TaskId,
            CommandId = ev.Info.CommandId,
            Status =  (TaskStatus)ev.Type
        };

        if (ev.Info.HasOutput)
            model.Output = ev.Info.Output.ToByteArray();
        
        return model;
    }
}
