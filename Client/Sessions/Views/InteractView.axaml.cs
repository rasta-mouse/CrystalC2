using Avalonia.Controls;
using Avalonia.Threading;

namespace Client.Sessions.Views;

public partial class InteractView : UserControl
{
    public InteractView()
    {
        InitializeComponent();
        AttachedToVisualTree += (_, _) => Dispatcher.UIThread.Post(() => CommandInput.Focus());
    }
}
