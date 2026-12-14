using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;

namespace Client.Core;

public interface IDialogService
{
    Task<TResult?> ShowDialogAsync<TResult>(
        DialogViewModel<TResult> viewModel,
        DialogOptions? options = null);

    Task<IReadOnlyList<IStorageFile>> OpenFilePickerAsync(FilePickerOpenOptions options);

    Task<IStorageFile?> SaveFilePickerAsync(FilePickerSaveOptions options);
}

public sealed record DialogOptions(
    string? Title = null,
    double? Width = null,
    double? Height = null);
