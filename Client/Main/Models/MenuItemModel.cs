using Client.Core;
using FluentAvalonia.UI.Controls;
using FluentIcons.Avalonia.Fluent;
using FluentIcons.Common;

namespace Client.Main.Models;

public sealed class MenuItemModel(string header, Symbol icon, ViewModel view)
{
    public string Header { get; } = header;
    public FAIconSource Icon { get; } = new SymbolIconSource { Symbol = icon };
    public ViewModel View { get; } = view;
}
