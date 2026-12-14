using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Threading;
using Client.Core;
using Client.Sessions.Models;
using Client.Sessions.Services;
using Client.Tasks.Models;
using Client.Tasks.Services;
using ReactiveUI;

namespace Client.Sessions.ViewModels;

public sealed class SessionsViewModel : ViewModel
{
    public ObservableCollection<SessionModel> Sessions { get; } = [];

    public SessionModel? HighlightedSession
    {
        get;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }
    
    public ObservableCollection<TabItemModel> SessionTabs { get; } = [];

    public TabItemModel? CurrentTab
    {
        get;
        set
        {
            this.RaiseAndSetIfChanged(ref field, value);
            
            if (value is null)
                return;
            
            // when selection changes, highlight the corresponding row
            var session = Sessions.FirstOrDefault(s => s.SessionId == value.Id);
            HighlightedSession = session;
        }
    }
    
    public ICommand InteractCommand { get; }
    public ICommand RemoveCommand { get; }
    public ICommand ExitCommand { get; }

    private readonly SessionService _sessions;
    private readonly TaskService _tasks;
    private readonly ICommandRegistry _commands;

    public SessionsViewModel(SessionService sessions, TaskService tasks, ICommandRegistry commands)
    {
        _sessions = sessions;
        _tasks = tasks;
        _commands = commands;
        
        _ = LoadSessions();
        
        _sessions.NewSession += OnNewSession;
        _sessions.SessionCheckedIn += OnSessionCheckedIn;
        _sessions.SessionStatusChanged += OnSessionStatusChanged;
        _sessions.SessionRemoved += OnSessionRemoved;

        InteractCommand = ReactiveCommand.Create<SessionModel?>(Interact);
        RemoveCommand = ReactiveCommand.CreateFromTask<SessionModel>(Remove);
        ExitCommand = ReactiveCommand.Create<SessionModel?>(Exit);
    }

    private void Exit(SessionModel? model)
    {
        if (model is null)
            return;

        var cmd = _commands.Commands.FirstOrDefault(c => c.CommandId == CommandCallbacks.ExitCommandId);
        cmd?.Callback([], new Sink(this, cmd));
    }

    private void OnNewSession(SessionModel model)
    {
        if (Sessions.Any(s => s.SessionId == model.SessionId))
            return;
        
        Dispatcher.UIThread.InvokeAsync(() => Sessions.Add(model));
    }
    
    private void OnSessionCheckedIn(SessionModel model)
    {
        var session = Sessions.SingleOrDefault(s => s.SessionId == model.SessionId);
        session?.UpdateLastSeen(model.LastSeen);
    }
    
    private void OnSessionStatusChanged(SessionModel model)
    {
        var session = Sessions.SingleOrDefault(s => s.SessionId == model.SessionId);
        
        if (session is null)
            return;
        
        session.UpdateHealth(model.Health);
        session.UpdateSleep(model.Sleep, model.Jitter);
    }
    
    private void OnSessionRemoved(SessionModel model)
    {
        var session = Sessions.SingleOrDefault(s => s.SessionId == model.SessionId);
        
        if (session is not null)
            Dispatcher.UIThread.Invoke(() => Sessions.Remove(session));
    }

    private async Task LoadSessions()
    {
        await foreach (var session in _sessions.ListSessions())
            await Dispatcher.UIThread.InvokeAsync(() => Sessions.Add(session));
    }

    private void Interact(SessionModel? session)
    {
        if (session is null)
            return;

        var tab = SessionTabs.SingleOrDefault(t => t.Id == session.SessionId);

        if (tab is null)
        {
            tab = new TabItemModel(session.SessionId, session.TabHeader, new InteractViewModel(session, _tasks, _commands));
            SessionTabs.Add(tab);
        }
        
        CurrentTab = tab;
    }
    
    private async Task Remove(SessionModel? session)
    {
        if (session is null)
            return;

        session.Dispose();
        await _sessions.RemoveSession(session);
    }

    private sealed class Sink(SessionsViewModel vm, CommandModel command) : ICommandContext
    {
        public uint BeaconId => vm.HighlightedSession!.SessionId;
        public CommandModel Command => command;

        public void Text(string text)
        {
        }

        public void Image(string path)
        {
        }

        public void BeaconInfo(string text)
        {
        }

        public void BeaconWarn(string text)
        {
        }

        public void BeaconSuccess(string text)
        {
        }

        public void BeaconError(string text)
        {
        }

        public IAsyncEnumerable<TaskOutputModel> ExecuteTask(uint beaconId, uint commandId, byte[]? data = null)
            => vm._tasks.ExecuteTask(beaconId, commandId, data);
    }
}
