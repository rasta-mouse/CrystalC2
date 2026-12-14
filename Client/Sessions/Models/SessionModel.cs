using System;
using Avalonia.Threading;
using ReactiveUI;

namespace Client.Sessions.Models;

public sealed class SessionModel : ReactiveObject, IDisposable
{
    public uint ListenerId { get; init; }
    public uint SessionId { get; init; }
    public string User { get; init; }
    public string Host { get; init; }
    public string Process { get; init; }
    public uint ProcessId { get; init; }
    public Flags Flags { get; init; }
    public uint Sleep { get; set; }
    public uint Jitter { get; set; }
    
    public DateTimeOffset FirstSeen { get; init; }
    public DateTimeOffset LastSeen { get; set; }
    public Health Health { get; set; }

    private readonly DispatcherTimer _timer = new();

    public SessionModel()
    {
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.IsEnabled = true;
        _timer.Tick += OnTick;
        _timer.Start();
    }

    private void OnTick(object? sender, EventArgs e)
        => this.RaisePropertyChanged(nameof(Last));

    public string ChipSessionArch
        => Flags.HasFlag(Flags.X86Session) ? "x86 proc" : "x64 proc";
    
    public string ChipSystemArch
        => Flags.HasFlag(Flags.X86System) ? "x86 os" : "x64 os";
    
    public bool IsElevated
        => Flags.HasFlag(Flags.Elevated);

    public string SleepJitter
        => $"{Sleep / 1000}s ± {Jitter}%";

    public string Last
    {
        get
        {
            var delta = DateTimeOffset.UtcNow - LastSeen;
            
            if (delta.TotalSeconds < 1)
                return $"{Math.Round(delta.TotalMilliseconds)}ms ago";
            if (delta.TotalMinutes < 1)
                return $"{Math.Round(delta.TotalSeconds)}s ago";
            if (delta.TotalHours < 1)
                return $"{Math.Round(delta.TotalMinutes)}m ago";
            if (delta.TotalDays < 1)
                return $"{Math.Round(delta.TotalHours)}h ago";

            return $"{Math.Round(delta.TotalDays)}d ago";
        }
    }
    
    public bool IsAlive
        => Health == Health.Active;

    public bool IsLost
        => Health == Health.Lost;
    
    public bool IsDead
        => Health == Health.Dead;
    
    public void UpdateLastSeen(DateTimeOffset lastSeen)
        => LastSeen = lastSeen;

    public void UpdateHealth(Health health)
    {
        Health = health;
        
        this.RaisePropertyChanged(nameof(IsAlive));
        this.RaisePropertyChanged(nameof(IsLost));
        this.RaisePropertyChanged(nameof(IsDead));
    }

    public void UpdateSleep(uint sleep, uint jitter)
    {
        Sleep = sleep;
        Jitter = jitter;
        
        this.RaisePropertyChanged(nameof(SleepJitter));
    }

    public string TabHeader
        => $"{User}@{Host}";

    public void Dispose()
    {
        _timer.Tick -= OnTick;
        _timer.Stop();
    }
}

[Flags]
public enum Flags
{
    None = 0,
    X86Session = 1,
    X86System = 2,
    Elevated = 4
}

public enum Health
{
    Unknown = 0,
    Active,
    Lost,
    Dead
}
