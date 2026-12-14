using Server.Core;
using Server.Sessions.Entities;
using Server.Sessions.Specifications;

namespace Server.Sessions.Services;

public sealed class SessionHealthService(
    IServiceScopeFactory factory)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            await using var scope = factory.CreateAsyncScope();
            var repo = scope.ServiceProvider.GetRequiredService<IRepository<SessionEntity>>();
            
            // get sessions we think are active
            var spec = new GetSessionsByStatusSpec(SessionStatus.Alive);
            var sessions = await repo.ListAsync(spec, ct);
            
            // loop over each one
            foreach (var session in sessions)
            {
                // figure out when we should have seen it
                // based on last known sleep interval & jitter
                var maxInterval = TimeSpan.FromMilliseconds(session.Sleep * (1.0 + session.Jitter / 100.0) + session.Sleep);
                var elapsed = DateTimeOffset.UtcNow - session.LastSeen;

                if (elapsed > maxInterval)
                {
                    // mark as lost
                    session.Lost();
                }
            }
            
            await repo.UpdateRangeAsync(sessions, ct);
            await Task.Delay(new TimeSpan(0, 1,  0), ct);
        }
    }
}
