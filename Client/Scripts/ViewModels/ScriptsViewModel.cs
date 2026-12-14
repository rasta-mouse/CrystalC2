using System.Collections.ObjectModel;
using System.Windows.Input;
using Client.Core;
using Client.Scripts.Models;
using Client.Scripts.Services;
using ReactiveUI;

namespace Client.Scripts.ViewModels;

public sealed class ScriptsViewModel : ViewModel
{
    private readonly IScriptService _scripts;
    private readonly IScriptConsole _console;

    public ObservableCollection<ScriptModel> Scripts => _scripts.Scripts;
    public ObservableCollection<string> ConsoleLines => _console.Lines;

    public ScriptModel? SelectedScript
    {
        get;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    public ICommand UnloadCommand { get; }
    public ICommand ClearConsoleCommand { get; }

    public ScriptsViewModel(IScriptService scripts, IScriptConsole console)
    {
        _scripts = scripts;
        _console = console;

        UnloadCommand = ReactiveCommand.Create<ScriptModel?>(script =>
        {
            if (script is null)
                return;

            _scripts.Unload(script);

            if (ReferenceEquals(SelectedScript, script))
                SelectedScript = null;
        });

        ClearConsoleCommand = ReactiveCommand.Create(_console.Clear);
    }

    public bool Load(string path) => _scripts.Load(path);
}
