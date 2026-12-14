using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Platform.Storage;
using Client.Core;
using ReactiveUI;

namespace Client.Listeners.ViewModels;

public sealed class CreateListenerViewModel : DialogViewModel<bool>
{
    public string Name { get; set; } = string.Empty;
    public ushort BindPort { get; set; } = 3333;

    public string? X86LibName
    {
        get;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }
    
    public byte[]? X86LibBytes { get; private set; }

    public string? X64LibName
    {
        get;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }
    
    public byte[]? X64LibBytes { get; private set; }
    public string? Variables { get; set; }

    public ICommand SelectX86Command { get; }
    public ICommand SelectX64Command { get; }
    public ICommand ConfirmCommand { get; }
    public ICommand CancelCommand { get; }

    private readonly IDialogService _dialogs;
    
    public CreateListenerViewModel(IDialogService dialogs)
    {
        _dialogs = dialogs;
        
        SelectX86Command = ReactiveCommand.CreateFromTask(SelectX86);
        SelectX64Command = ReactiveCommand.CreateFromTask(SelectX64);
        ConfirmCommand = ReactiveCommand.Create(() => Close(true));
        CancelCommand = ReactiveCommand.Create(() => Close(false));
    }

    private async Task SelectX86()
    {
        var result = await _dialogs.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Select X86 Library",
                AllowMultiple = false,
                FileTypeFilter =
                [
                    new FilePickerFileType("ZIP")
                    {
                        Patterns = ["*.x86.zip"]
                    }
                ]
            });

        if (result.Count == 0)
            return;

        await using var s = await result[0].OpenReadAsync();
        using var ms = new MemoryStream();
        await s.CopyToAsync(ms);

        X86LibBytes = ms.ToArray();
        X86LibName = result[0].Name;
    }

    private async Task SelectX64()
    {
        var result = await _dialogs.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Select X64 Library",
                AllowMultiple = false,
                FileTypeFilter =
                [
                    new FilePickerFileType("ZIP")
                    {
                        Patterns = ["*.x64.zip"]
                    }
                ]
            });
        
        if (result.Count == 0)
            return;
        
        await using var s = await result[0].OpenReadAsync();
        using var ms = new MemoryStream();
        await s.CopyToAsync(ms);
        
        X64LibBytes = ms.ToArray();
        X64LibName = result[0].Name;
    }
}
