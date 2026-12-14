using Avalonia.Media.Imaging;
using Client.Core;

namespace Client.Tasks.ViewModels;

public sealed class ImageOutputViewModel(string path) : ViewModel
{
    public Bitmap Source { get; } = new(path);
}
