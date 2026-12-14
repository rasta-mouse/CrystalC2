using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Client.Sessions.Models;

namespace Client.Sessions.Controls;

public sealed class CommandBox : TemplatedControl
{
    public static readonly StyledProperty<IEnumerable<CommandModel>?> CommandsProperty =
        AvaloniaProperty.Register<CommandBox, IEnumerable<CommandModel>?>(nameof(Commands));

    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<CommandBox, string?>(nameof(Text), defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<ICommand?> ExecuteCommandProperty =
        AvaloniaProperty.Register<CommandBox, ICommand?>(nameof(ExecuteCommand));

    public static readonly StyledProperty<string?> WatermarkProperty =
        AvaloniaProperty.Register<CommandBox, string?>(nameof(Watermark));

    public IEnumerable<CommandModel>? Commands
    {
        get => GetValue(CommandsProperty);
        set => SetValue(CommandsProperty, value);
    }

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public ICommand? ExecuteCommand
    {
        get => GetValue(ExecuteCommandProperty);
        set => SetValue(ExecuteCommandProperty, value);
    }

    public string? Watermark
    {
        get => GetValue(WatermarkProperty);
        set => SetValue(WatermarkProperty, value);
    }

    private TextBox? _textBox;
    private Popup? _popup;
    private ListBox? _list;

    public new void Focus() => _textBox?.Focus();

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (_textBox is not null)
            _textBox.KeyDown -= OnTextBoxKeyDown;

        if (_list is not null)
            _list.PointerReleased -= OnListPointerReleased;

        _textBox = e.NameScope.Find<TextBox>("PART_TextBox");
        _popup = e.NameScope.Find<Popup>("PART_Popup");
        _list = e.NameScope.Find<ListBox>("PART_List");

        if (_textBox is not null)
            _textBox.KeyDown += OnTextBoxKeyDown;

        if (_list is not null)
            _list.PointerReleased += OnListPointerReleased;

        if (_popup is not null && _textBox is not null)
        {
            _popup.PlacementTarget = _textBox;
            _popup.Placement = PlacementMode.TopEdgeAlignedLeft;
        }

        UpdateMatches();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == TextProperty || change.Property == CommandsProperty)
            UpdateMatches();
    }

    private void UpdateMatches()
    {
        if (_list is null)
            return;

        var text = Text ?? string.Empty;
        var token = text.Split(' ', 2)[0];

        var matches = string.IsNullOrEmpty(text)
            ? Array.Empty<CommandModel>()
            : (Commands ?? [])
            .Where(c => c.Alias.StartsWith(token, StringComparison.OrdinalIgnoreCase))
            .ToArray();

        _list.ItemsSource = matches;

        var match = matches.FirstOrDefault(c =>
                        string.Equals(c.Alias, token, StringComparison.OrdinalIgnoreCase))
                    ?? matches.FirstOrDefault();

        _list.SelectedItem = match;
        _popup?.IsOpen = matches.Length > 0;
    }

    private void OnTextBoxKeyDown(object? sender, KeyEventArgs e)
    {
        if (_list is null)
            return;

        switch (e.Key)
        {
            case Key.Enter:
            {
                Submit();
                e.Handled = true;

                break;
            }

            case Key.Down:
            {
                if (_list.ItemCount > 0)
                    _list.SelectedIndex = Math.Min(_list.SelectedIndex + 1, _list.ItemCount - 1);

                e.Handled = true;
                break;
            }

            case Key.Up:
            {
                if (_list.ItemCount > 0)
                    _list.SelectedIndex = Math.Max(_list.SelectedIndex - 1, 0);

                e.Handled = true;
                break;
            }

            case Key.Escape:
            {
                _popup?.IsOpen = false;
                e.Handled = true;

                break;
            }

            case Key.Tab:
            {
                if (_list.SelectedItem is CommandModel cmd && _textBox is not null)
                {
                    Text = cmd.Alias + " ";
                    _textBox.CaretIndex = Text.Length;
                }

                e.Handled = true;
                break;
            }
        }
    }

    private void OnListPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (e.InitialPressMouseButton != MouseButton.Left || _list?.SelectedItem is not CommandModel cmd ||
            _textBox is null)
            return;

        Text = cmd.Alias + " ";
        _textBox.CaretIndex = Text.Length;
        _textBox.Focus();
    }

    private void Submit()
    {
        var text = Text;

        if (string.IsNullOrWhiteSpace(text))
            return;

        // if the typed first token is a prefix (not exact) and a suggestion
        // is highlighted, auto-complete before dispatching
        if (_list?.SelectedItem is CommandModel selected)
        {
            var spaceIdx = text.IndexOf(' ');
            var token = spaceIdx < 0 ? text : text[..spaceIdx];
            var rest = spaceIdx < 0 ? "" : text[(spaceIdx + 1)..];

            if (!string.Equals(token, selected.Alias, StringComparison.OrdinalIgnoreCase))
                text = string.IsNullOrEmpty(rest) ? selected.Alias : $"{selected.Alias} {rest}";
        }

        ExecuteCommand?.Execute(text);
        Text = string.Empty;
    }
}
