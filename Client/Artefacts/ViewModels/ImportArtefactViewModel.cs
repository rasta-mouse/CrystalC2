using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Platform.Storage;
using Client.Core;
using ReactiveUI;

namespace Client.Artefacts.ViewModels;

public sealed class ImportArtefactViewModel : DialogViewModel<bool>
{
    public string Name
    {
        get;
        set => this.RaiseAndSetIfChanged(ref field, value);
    } = string.Empty;

    public byte[]? Bytes { get; private set; }
    
    public ICommand SelectFileCommand { get; }
    public ICommand ConfirmCommand { get; }
    public ICommand CancelCommand { get; }
    
    private readonly IDialogService _dialogs;

    public ImportArtefactViewModel(IDialogService dialogs)
    {
        _dialogs = dialogs;

        SelectFileCommand = ReactiveCommand.CreateFromTask(SelectFiles);
        ConfirmCommand = ReactiveCommand.Create(() => Close(true));
        CancelCommand = ReactiveCommand.Create(() => Close(false));
    }

    private async Task SelectFiles()
    {
        var result = await _dialogs.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Select Artefact",
                AllowMultiple = false
            });
        
        if (result.Count == 0)
            return;
        
        await using var s = await result[0].OpenReadAsync();
        using var ms = new MemoryStream();
        await s.CopyToAsync(ms);
        
        Bytes = ms.ToArray();
        Name = result[0].Name;
    }
}
