using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Threading;
using Client.Core;
using Client.Listeners.Models;
using Client.Listeners.Services;
using ReactiveUI;

namespace Client.Listeners.ViewModels;

public sealed class ListenersViewModel : DialogViewModel<ListenerModel>
{
    private readonly IDialogService _dialogs;
    private readonly ListenerService _listeners;

    public ObservableCollection<ListenerModel> Listeners { get; } = [];

    public ListenerModel? SelectedListener
    {
        get;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    public bool DialogMode { get; init; }

    public ICommand SelectListenerCommand { get; }
    public ICommand CreateListenerCommand { get; }
    public ICommand DeleteListenerCommand { get; }

    public ListenersViewModel(ListenerService listeners, IDialogService dialogs)
    {
        _listeners = listeners;
        _dialogs = dialogs;

        SelectListenerCommand = ReactiveCommand.Create<ListenerModel?>(SelectListener);
        CreateListenerCommand = ReactiveCommand.CreateFromTask(CreateListener);
        DeleteListenerCommand = ReactiveCommand.CreateFromTask<ListenerModel?>(DeleteListener);

        _ = LoadListeners();
        
        _listeners.ListenerCreated += OnListenerCreated;
        _listeners.ListenerDeleted += OnListenerDeleted;
    }

    private async Task LoadListeners()
    {
        await foreach (var listener in _listeners.ListListeners())
            await Dispatcher.UIThread.InvokeAsync(() => Listeners.Add(listener));
    }

    private void SelectListener(ListenerModel? listener)
    {
        Close(listener);
    }
    
    private async Task CreateListener()
    {
        var vm = new CreateListenerViewModel(_dialogs);

        var success = await _dialogs.ShowDialogAsync(
            vm,
            new DialogOptions(Title: "Create Listener", Width: 350, Height: 400));

        if (success is not true)
            return;

        await _listeners.CreateListener(
            vm.Name,
            vm.BindPort,
            vm.X86LibName,
            vm.X86LibBytes,
            vm.X64LibName,
            vm.X64LibBytes,
            vm.Variables);
    }

    private async Task DeleteListener(ListenerModel? listener)
    {
        if (listener is null)
            return;

        await _listeners.DeleteListener(listener);
    }
    
    private void OnListenerCreated(ListenerModel listener)
    {
        Dispatcher.UIThread.InvokeAsync(() => Listeners.Add(listener));
    }
    
    private void OnListenerDeleted(ListenerModel model)
    {
        var listener = Listeners.SingleOrDefault(l => l.Id == model.Id);
        
        if (listener is null)
            return;
        
        Dispatcher.UIThread.InvokeAsync(() => Listeners.Remove(listener));
    }
}
