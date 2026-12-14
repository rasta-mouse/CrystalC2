using CrystalC2.Sessions.Services;
using Server.Core;
using Server.Sessions.Events;

namespace Server.Sessions.Entities;

public sealed class SessionEntity : EntityBase
{
    public uint ListenerId { get; private set; }
    public string Username { get; private set; }
    public string Hostname { get; private set; }
    public string Process { get; private set; }
    public uint ProcessId { get; private set; }
    public ushort Flags { get; private set; }
    public uint Sleep { get; private set; }
    public ushort Jitter { get; private set; }
    public DateTimeOffset FirstSeen { get; private set; }
    public DateTimeOffset LastSeen { get; private set; }
    public SessionStatus Status { get; private set; }

    public static SessionEntity Create(uint listenerId, uint sessionId, string username, string hostname, string process, uint processId, ushort flags, uint sleep, ushort jitter)
    {
        var session = new SessionEntity
        {
            ListenerId = listenerId,
            Id = sessionId,
            Username = username,
            Hostname = hostname,
            Process = process,
            ProcessId = processId,
            Flags = flags,
            Sleep = sleep,
            Jitter = jitter
        };
        
        session.FirstSeen = session.LastSeen = DateTimeOffset.UtcNow;
        session.Status = SessionStatus.Alive;
        
        session.RegisterDomainEvent(new SessionDomainEvent(SessionEventType.SessionEventNew, session));
        
        return session;
    }

    public void Checkin()
    {
        // update last seen
        LastSeen = DateTimeOffset.UtcNow;
        RegisterDomainEvent(new SessionDomainEvent(SessionEventType.SessionEventCheckin, this));

        // did the status change
        if (Status is not SessionStatus.Alive)
        {
            Status = SessionStatus.Alive;
            RegisterDomainEvent(new SessionDomainEvent(SessionEventType.SessionEventStatusChanged, this));
        }
    }

    public void UpdateSleep(uint sleep, ushort? jitter)
    {
        Sleep = sleep;
        
        if (jitter is not null)
            Jitter = jitter.Value;
        
        RegisterDomainEvent(new SessionDomainEvent(SessionEventType.SessionEventStatusChanged, this));
    }

    public void Lost()
    {
        if (Status is SessionStatus.Lost)
            return;
        
        Status = SessionStatus.Lost;
        RegisterDomainEvent(new SessionDomainEvent(SessionEventType.SessionEventStatusChanged, this));
    }

    public void Dead()
    {
        if (Status is SessionStatus.Dead)
            return;
        
        Status = SessionStatus.Dead;
        RegisterDomainEvent(new SessionDomainEvent(SessionEventType.SessionEventStatusChanged, this));
    }
}

public enum SessionStatus
{
    Unknown = 0,
    Alive,
    Lost,
    Dead
}
