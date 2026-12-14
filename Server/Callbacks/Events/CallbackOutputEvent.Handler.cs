using Mediator;
using Server.Core;
using Server.Sessions.Entities;
using Server.Sessions.Specifications;
using Server.Tasks.Entities;
using Server.Tasks.Specifications;

namespace Server.Callbacks.Events;

public sealed class CallbackOutputEventHandler(
    IRepository<TaskEntity> taskRepo,
    IRepository<SessionEntity> sessionRepo)
    : INotificationHandler<CallbackOutputEvent>
{
    public async ValueTask Handle(
        CallbackOutputEvent ev,
        CancellationToken ct)
    {
        if (ev.Data is not CallbackOutput output)
            return;

        // find original task
        var taskSpec = new GetTaskByIdSpec(output.TaskId);
        var task = await taskRepo.FirstOrDefaultAsync(taskSpec, ct);

        if (task is null)
            return;

        // update the task with the received data
        task.Update(output.Data);

        // set complete if needed
        if (output.Completed)
            task.SetCompleted();

        await taskRepo.UpdateAsync(task, ct);

        // special actions?
        switch (output.CallbackType)
        {
            case 3:
            {
                // get the session
                var sessionSpec = new GetSessionByIdSpec(task.BeaconId);
                var session = await sessionRepo.FirstOrDefaultAsync(sessionSpec, ct);

                if (session is null)
                    return;
                
                // recover the sleep/jitter values
                await using var ms = new MemoryStream(task.Data!);
                using var br = new BinaryReader(ms);

                var sleep = br.ReadUInt32();
                ushort? jitter = null;

                if (ms.Position < ms.Length)
                {
                    jitter = br.ReadUInt16();
                }
                
                session.UpdateSleep(sleep, jitter);
                await sessionRepo.UpdateAsync(session, ct);
                
                break;
            }
                
            case 4:
            {
                // get the session
                var sessionSpec = new GetSessionByIdSpec(task.BeaconId);
                var session = await sessionRepo.FirstOrDefaultAsync(sessionSpec, ct);

                if (session is null)
                    return;

                session.Dead();
                await sessionRepo.UpdateAsync(session, ct);
                
                break;
            }
        }
    }
}
