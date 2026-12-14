using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Platform.Storage;
using Client.Artefacts.Models;
using Client.Artefacts.Services;
using Client.Core;
using Client.Listeners.Models;
using Client.Listeners.Services;
using Client.Listeners.ViewModels;
using ReactiveUI;

namespace Client.Artefacts.ViewModels;

public sealed class GenerateArtefactViewModel : DialogViewModel<bool>
{
    private readonly IDialogService _dialogs;
    private readonly ListenerService _listeners;
    private readonly CrystalService _cpl;
    private readonly IOutputTypeRegistry _outputTypes;

    public ListenerModel? Listener
    {
        get;
        private set => this.RaiseAndSetIfChanged(ref field, value);
    }

    public bool X64 { get; set; } = true;
    private string Arch => X64 ? "x64" : "x86";

    public uint Sleep { get; set; } = 5;
    public byte Jitter { get; set; } = 0;

    public ObservableCollection<string> ExitFunctions { get; } = ["ExitProcess", "ExitThread"];
    public string ExitFunction { get; set; }

    public ObservableCollection<OutputType> Outputs { get; }
    public OutputType Output { get; set; }

    public bool AddToStore { get; set; }

    public string Name { get; private set; }
    public byte[] Bytes { get; private set; }

    public ICommand SelectListenerCommand { get; }
    public ICommand ConfirmCommand { get; }
    public ICommand CancelCommand { get; }

    public GenerateArtefactViewModel(IDialogService dialogs, ListenerService listeners, CrystalService cpl, IOutputTypeRegistry outputTypes)
    {
        _dialogs = dialogs;
        _listeners = listeners;
        _cpl = cpl;
        _outputTypes = outputTypes;

        Outputs = outputTypes.OutputTypes;

        SelectListenerCommand = ReactiveCommand.CreateFromTask(SelectListener);
        ConfirmCommand = ReactiveCommand.CreateFromTask(GenerateArtefact);
        CancelCommand = ReactiveCommand.Create(() => Close(false));

        ExitFunction = ExitFunctions[0];
        Output = Outputs[0];
    }

    private async Task SelectListener()
    {
        var vm = new ListenersViewModel(_listeners, _dialogs) { DialogMode = true };
        Listener = await _dialogs.ShowDialogAsync(
            vm,
            new DialogOptions("Select Listener", 500, 250));
    }

    private async Task GenerateArtefact()
    {
        if (Listener is null)
            return;

        var request = new CrystalRequest
        {
            Parameters =
            {
                // set arch
                Arch = Arch
            }
        };

        // grab the transport library
        var transportName = X64 ? Listener.X64LibName : Listener.X86LibName;
        var transportBytes = X64 ? Listener.X64LibBytes : Listener.X86LibBytes;

        if (transportBytes is null)
            return;
        
        // drop it to disk
        var path = Path.Combine(AppContext.BaseDirectory, "External", transportName);
        await File.WriteAllBytesAsync(path, transportBytes);

        // set required variables
        request.Environment.Add("%sleep", (Sleep * 1000).ToString()); // convert to ms
        request.Environment.Add("%jitter", Jitter.ToString());
        request.Environment.Add("%exit", ExitFunction.Equals("ExitProcess", StringComparison.InvariantCultureIgnoreCase) ? "0" : "1");
        request.Environment.Add("%transport", transportName);
        
        // set custom variables
        foreach (var var in Listener.Variables)
            request.Environment.Add(var.Key, var.Value);

        // build the artefact
        var response = await _cpl.Submit(request);

        if (response is null || !response.Success)
            return;

        var outputBytes = response.RawOutput!;

        if (Output.Callback is { } outputCallback)
        {
            var ctx = new OutputTypeContext
            {
                Coff = outputBytes,
                Arch = Arch,
                Environment = new Dictionary<string, object>
                {
                    ["$OBJECT"] = outputBytes
                }
            };

            var transformed = outputCallback(ctx);

            if (transformed is null)
            {
                File.Delete(path);
                return;
            }

            outputBytes = transformed;
        }

        // don't offer to save if we're adding to the store
        if (!AddToStore)
        {
            var file = await _dialogs.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save Artefact",
                SuggestedFileName = $"beacon_{Arch}.{Output.Extension}",
                FileTypeChoices =
                [
                    new FilePickerFileType(Output.Name.ToUpperInvariant()) { Patterns = [$"*.{Output.Extension}"] }
                ]
            });

            if (file is null)
            {
                Close(false);
                return;
            }

            await using var s = await file.OpenWriteAsync();
            await using var bw = new BinaryWriter(s);
            bw.Write(outputBytes);
        }

        // delete the transport
        File.Delete(path);

        Name = $"beacon_{Arch}.{Output.Extension}";
        Bytes = outputBytes;
        Close(AddToStore);
    }
}
