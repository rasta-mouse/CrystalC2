using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Avalonia.Threading;
using Client.Core;
using Client.Sessions.Models;
using Client.Sessions.Services;
using Client.Tasks.Models;
using Client.Tasks.Services;
using Client.Tasks.ViewModels;
using Client.Utilities;
using ReactiveUI;

using static Client.Tasks.ViewModels.BeaconSeverity;

namespace Client.Sessions.ViewModels;

public sealed class InteractViewModel : ViewModel
{
    private readonly SessionModel _session;
    private readonly TaskService _tasks;
    private readonly ICommandRegistry _registry;

    public ICommand ExecuteCommand { get; }
    public ICommand ClearOutputsCommand { get; }

    public ObservableCollection<CommandModel> Commands => _registry.Commands;

    public ObservableCollection<ViewModel> TaskOutputs { get; } = [];

    public string? CommandText
    {
        get;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    public InteractViewModel(SessionModel session, TaskService tasks, ICommandRegistry registry)
    {
        _session = session;
        _tasks = tasks;
        _registry = registry;

        ExecuteCommand = ReactiveCommand.Create<string?>(DispatchTask);
        ClearOutputsCommand = ReactiveCommand.Create(TaskOutputs.Clear);
    }

    private void DispatchTask(string? input)
    {
        if (string.IsNullOrEmpty(input))
            return;

        var parts = SplitCommandLine(input);

        if (parts.Length == 0)
            return;

        var alias = parts[0];
        var args = parts.Skip(1).ToArray();

        var cmd = _registry.Commands.FirstOrDefault(c =>
            string.Equals(c.Alias, alias, StringComparison.OrdinalIgnoreCase));

        if (cmd is not null)
            _ = cmd.Callback(args, new Sink(this, cmd));

        CommandText = string.Empty;
    }

    private static string[] SplitCommandLine(string commandLine)
    {
        var inQuotes = false;

        return commandLine.Split(c =>
            {
                if (c is '\"' or '\'')
                    inQuotes = !inQuotes;

                return !inQuotes && c == ' ';
            })
            .Select(arg => arg.Trim().TrimMatchingQuotes('\"').TrimMatchingQuotes('\''))
            .Where(arg => !string.IsNullOrEmpty(arg))
            .ToArray();
    }
    
    private sealed class Sink(InteractViewModel vm, CommandModel command) : ICommandContext
    {
        public uint BeaconId => vm._session.SessionId;
        public CommandModel Command => command;

        public void Text(string text)
        {
            var output = new TextOutputViewModel(text);
            Dispatcher.UIThread.Post(() => vm.TaskOutputs.Add(output));
        }

        public void Image(string path)
        {
            var output = new ImageOutputViewModel(path);
            Dispatcher.UIThread.Post(() => vm.TaskOutputs.Add(output));
        }

        public void BeaconInfo(string text) => Beacon(Info, text);
        public void BeaconWarn(string text) => Beacon(Warn, text);
        public void BeaconSuccess(string text) => Beacon(Success, text);
        public void BeaconError(string text) => Beacon(Error, text);

        private void Beacon(BeaconSeverity severity, string text)
        {
            var output = new BeaconOutputViewModel(severity, text);
            Dispatcher.UIThread.Post(() => vm.TaskOutputs.Add(output));
        }

        public IAsyncEnumerable<TaskOutputModel> ExecuteTask(uint beaconId, uint commandId, byte[]? data = null)
            => vm._tasks.ExecuteTask(beaconId, commandId, data);
    }
}
