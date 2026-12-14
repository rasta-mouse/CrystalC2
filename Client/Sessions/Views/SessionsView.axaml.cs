using Avalonia.Controls;
using Client.Sessions.Models;
using Client.Sessions.ViewModels;
using FluentAvalonia.UI.Controls;

namespace Client.Sessions.Views;

public partial class SessionsView : UserControl
{
    public SessionsView()
    {
        InitializeComponent();
    }

    private void FATabView_OnTabCloseRequested(FATabView sender, FATabViewTabCloseRequestedEventArgs args)
    {
        if (sender.DataContext is not SessionsViewModel vm)
            return;
        
        if (args.Item is not TabItemModel tab)
            return;

        vm.SessionTabs.Remove(tab);
    }
}
