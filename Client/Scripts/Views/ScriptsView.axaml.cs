using System.Collections.Specialized;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Client.Scripts.ViewModels;

namespace Client.Scripts.Views;

public partial class ScriptsView : UserControl
{
    public ScriptsView()
    {
        InitializeComponent();

        ConsoleOutput.Loaded += (_, _) =>
        {
            if (ConsoleOutput.ItemsSource is INotifyCollectionChanged col)
                col.CollectionChanged += (_, _) => ConsoleOutput.ScrollIntoView(ConsoleOutput.ItemCount - 1);
        };
    }

    private async void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button btn)
            return;
        
        if (btn.DataContext is not ScriptsViewModel vm)
            return;
        
        var top = TopLevel.GetTopLevel(this);
        
        if (top is null)
            return;

        var file = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open LUA Script",
            AllowMultiple = false,
            SuggestedFileType = new FilePickerFileType("LUA Script")
            {
                Patterns = ["*.lua"]
            }
        });
        
        if (file.Count == 0)
            return;

        var path = file[0].Path.AbsolutePath;
        if (!vm.Load(path))
        {
            // TODO: surface load failure to the user
        }
    }
}
