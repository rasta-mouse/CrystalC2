using Avalonia.Controls;
using Avalonia.Media;
using Client.Tasks.ViewModels;

namespace Client.Tasks.Views;

public partial class BeaconOutputView : UserControl
{
    private static readonly IBrush BlueBrush = new SolidColorBrush(Color.FromRgb(0x33, 0x99, 0xFF));
    private static readonly IBrush AmberBrush = new SolidColorBrush(Color.FromRgb(0xFF, 0xBF, 0x00));
    private static readonly IBrush GreenBrush = new SolidColorBrush(Color.FromRgb(0x00, 0xCC, 0x66));
    private static readonly IBrush RedBrush = new SolidColorBrush(Color.FromRgb(0xFF, 0x44, 0x44));

    public BeaconOutputView()
    {
        InitializeComponent();
        DataContextChanged += (_, _) => ApplyColor();
    }

    private void ApplyColor()
    {
        if (DataContext is not BeaconOutputViewModel vm)
            return;

        PrefixBlock.Foreground = vm.Severity switch
        {
            BeaconSeverity.Info    => BlueBrush,
            BeaconSeverity.Warn    => AmberBrush,
            BeaconSeverity.Success => GreenBrush,
            BeaconSeverity.Error   => RedBrush,
            _                      => Foreground
        };
    }
}
