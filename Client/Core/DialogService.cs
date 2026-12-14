using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform;
using Avalonia.Platform.Storage;

namespace Client.Core;

public sealed class DialogService : IDialogService
{
    private static readonly WindowIcon AppIcon = new(AssetLoader.Open(new Uri("avares://CrystalC2/Assets/avalonia-logo.ico")));

    public async Task<TResult?> ShowDialogAsync<TResult>(
        DialogViewModel<TResult> viewModel,
        DialogOptions? options = null)
    {
        var owner = GetActiveWindow();

        var sizeToContent = options?.Width is null && options?.Height is null
                ? SizeToContent.WidthAndHeight
                : SizeToContent.Manual;

        var window = new Window
        {
            Content = viewModel,
            DataContext = viewModel,
            Title = options?.Title ?? string.Empty,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            SizeToContent = sizeToContent,
            Icon = AppIcon
        };

        if (options?.Width is { } w) window.Width = w;
        if (options?.Height is { } h) window.Height = h;

        TResult? result = default;

        viewModel.CloseRequested += OnCloseRequested;

        try
        {
            await window.ShowDialog(owner);
        }
        finally
        {
            viewModel.CloseRequested -= OnCloseRequested;
        }

        return result;

        void OnCloseRequested(TResult? r)
        {
            result = r;
            window.Close();
        }
    }

    public Task<IReadOnlyList<IStorageFile>> OpenFilePickerAsync(FilePickerOpenOptions options)
        => GetActiveWindow().StorageProvider.OpenFilePickerAsync(options);

    public Task<IStorageFile?> SaveFilePickerAsync(FilePickerSaveOptions options)
        => GetActiveWindow().StorageProvider.SaveFilePickerAsync(options);

    private static Window GetActiveWindow()
    {
        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
            throw new InvalidOperationException("No desktop application lifetime available.");

        var active = desktop.Windows.FirstOrDefault(w => w.IsActive);

        return active
            ?? desktop.MainWindow
            ?? throw new InvalidOperationException("No top-level window available.");
    }
}
