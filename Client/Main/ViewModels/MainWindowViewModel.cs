using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Client.Core;
using Client.Listeners.ViewModels;
using Client.Main.Models;
using Client.Artefacts.ViewModels;
using Client.Scripts.ViewModels;
using Client.Sessions.ViewModels;
using FluentIcons.Common;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI;

namespace Client.Main.ViewModels;

public sealed class MainWindowViewModel : ViewModel
{
    public ObservableCollection<MenuItemModel> MenuItems { get; } = [];

    public MenuItemModel? SelectedMenu
    {
        get;
        set
        {
            this.RaiseAndSetIfChanged(ref field, value);
            CurrentView = value?.View;
        } 
    }
    
    public ViewModel? CurrentView
    {
        get;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    public MainWindowViewModel(IServiceProvider sp)
    {
        MenuItems.Add(new MenuItemModel("Listeners", Symbol.Headphones, sp.GetRequiredService<ListenersViewModel>()));
        MenuItems.Add(new MenuItemModel("Sessions", Symbol.Desktop, sp.GetRequiredService<SessionsViewModel>()));
        MenuItems.Add(new MenuItemModel("Scripts", Symbol.Script, sp.GetRequiredService<ScriptsViewModel>()));
        MenuItems.Add(new MenuItemModel("Artefacts", Symbol.Box, sp.GetRequiredService<ArtefactsViewModel>()));

        SelectedMenu = MenuItems[1];
    }
}
