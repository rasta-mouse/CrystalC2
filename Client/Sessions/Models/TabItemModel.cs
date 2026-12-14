using Client.Core;
using FluentAvalonia.UI.Controls;
using FluentIcons.Avalonia.Fluent;
using FluentIcons.Common;

namespace Client.Sessions.Models;

public sealed class TabItemModel(uint id, string header, ViewModel content)
{
    public uint Id { get; } = id;
    public string Header { get; } = header;
    public FAIconSource Icon { get; } = new SymbolIconSource { Symbol = Symbol.Bot };
    public ViewModel Content { get; } = content;
}
