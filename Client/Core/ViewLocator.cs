using System;
using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace Client.Core;

[RequiresUnreferencedCode("Default implementation of ViewLocator involves reflection which may be trimmed away.")]
public sealed class ViewLocator : IDataTemplate
{
    public Control? Build(object? param)
    {
        if (param is null)
            return null;

        var name = param.GetType().FullName!.Replace("ViewModel", "View", StringComparison.Ordinal);
        var type = Type.GetType(name);

        return type is null
            ? new TextBlock { Text = "View Not Found: " + name }
            : Activator.CreateInstance(type) as Control;
    }

    public bool Match(object? data)
        => data is ViewModel;
}
