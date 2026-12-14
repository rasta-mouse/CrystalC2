using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Client.Artefacts.Models;
using Client.Artefacts.Services;
using Client.Core;
using Client.Listeners.Services;
using ReactiveUI;

namespace Client.Artefacts.ViewModels;

public sealed class ArtefactsViewModel : ViewModel
{
    public ObservableCollection<ArtefactModel> Artefacts { get; } = [];
    
    public ArtefactModel? SelectedArtefact
    {
        get;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }
    
    public ICommand GenerateArtefactCommand { get; }
    public ICommand ImportArtefactCommand { get; }
    public ICommand ExportArtefactCommand { get; }
    public ICommand DeleteArtefactCommand { get; }

    private readonly ArtefactService _artefacts;
    private readonly IDialogService _dialogs;
    private readonly ListenerService _listeners;
    private readonly CrystalService _cpl;
    private readonly IOutputTypeRegistry _outputTypes;

    public ArtefactsViewModel(ArtefactService artefacts, IDialogService dialogs, ListenerService listeners, CrystalService cpl, IOutputTypeRegistry outputTypes)
    {
        _artefacts = artefacts;
        _dialogs = dialogs;
        _listeners = listeners;
        _cpl = cpl;
        _outputTypes = outputTypes;

        GenerateArtefactCommand = ReactiveCommand.CreateFromTask(GenerateArtefact);
        ImportArtefactCommand = ReactiveCommand.CreateFromTask(ImportArtefact);
        ExportArtefactCommand = ReactiveCommand.CreateFromTask<ArtefactModel>(ExportArtefact);
        DeleteArtefactCommand = ReactiveCommand.CreateFromTask<ArtefactModel>(DeleteArtefact);
        
        _ = LoadArtefacts();
        
        _artefacts.ArtefactCreated += OnArtefactCreated;
        _artefacts.ArtefactDeleted += OnArtefactDeleted;
    }

    private async Task LoadArtefacts()
    {
        await foreach(var payload in _artefacts.ListArtefacts())
            await Dispatcher.UIThread.InvokeAsync(() => Artefacts.Add(payload));
    }
    
    private async Task GenerateArtefact()
    {
        var vm = new GenerateArtefactViewModel(_dialogs, _listeners, _cpl, _outputTypes);
        var store = await _dialogs.ShowDialogAsync(
            vm,
            new DialogOptions("Generate Artefact", 300, 400));
        
        if (store is not true)
            return;
        
        await _artefacts.CreateArtefact(
            vm.Name,
            vm.Bytes);
    }
    
    private async Task ImportArtefact()
    {
        var vm = new ImportArtefactViewModel(_dialogs);
        var success = await _dialogs.ShowDialogAsync(
            vm,
            new DialogOptions("Import Artefact", 350, 500));

        if (success is not true || vm.Bytes is null)
            return;

        await _artefacts.CreateArtefact(
            vm.Name,
            vm.Bytes);
    }
    
    private async Task ExportArtefact(ArtefactModel? model)
    {
        if (model is null)
            return;
        
        var parts = model.Name.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var file = await _dialogs.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save Artefact",
            SuggestedFileName = model.Name,
            FileTypeChoices =
            [
                new FilePickerFileType("Artefact") { Patterns = [$"*.{parts.Last()}"] }
            ]
        });
        
        if (file is null)
            return;
        
        await using var s = await file.OpenWriteAsync();
        await using var bw = new BinaryWriter(s);
        bw.Write(model.Bytes);
    }
    
    private async Task DeleteArtefact(ArtefactModel? model)
    {
        if (model is null)
            return;
        
        await _artefacts.DeleteArtefact(model);
    }

    private void OnArtefactCreated(ArtefactModel artefact)
    {
        Dispatcher.UIThread.InvokeAsync(() => Artefacts.Add(artefact));
    }
    
    private void OnArtefactDeleted(ArtefactModel model)
    {
        var artefact = Artefacts.SingleOrDefault(l => l.Id == model.Id);
        
        if (artefact is null)
            return;
        
        Dispatcher.UIThread.InvokeAsync(() => Artefacts.Remove(artefact));
    }
}
