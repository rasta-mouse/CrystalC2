using Client.Core;

namespace Client.Tasks.ViewModels;

public sealed class TextOutputViewModel(string text) : ViewModel
{
    public string Text { get; } = text;
}
