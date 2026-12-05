using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;

namespace Tavstal.SaplingLauncher.Desktop.Services.Storage.Abstractions;

/// <summary>
///     Defines clipboard and file picker operations for the launcher.
/// </summary>
public interface IFilePickerService
{
    /// <summary>
    ///     Copies text to the system clipboard.
    /// </summary>
    /// <param name="text">The text to copy.</param>
    /// <returns>A task that completes when the text has been copied.</returns>
    Task SetClipboardTextAsync(string text);

    /// <summary>
    ///     Copies an image to the system clipboard.
    /// </summary>
    /// <param name="bitmap">The image to copy. No action is taken when it is <see langword="null" />.</param>
    /// <returns>A task that completes when the image has been copied.</returns>
    Task SetClipboardImageAsync(Bitmap? bitmap);

    /// <summary>
    ///     Opens a dialog to choose a single file.
    /// </summary>
    /// <param name="title">The title of the dialog.</param>
    /// <param name="filterName">The name of the file type filter.</param>
    /// <param name="patterns">The file patterns to show in the dialog.</param>
    /// <returns>A task that resolves to the chosen file path, or <see langword="null" /> if none was chosen.</returns>
    Task<string?> OpenFilePickerAsync(string title, string filterName, string[] patterns);

    /// <summary>
    ///     Opens a dialog to choose several files.
    /// </summary>
    /// <param name="title">The title of the dialog.</param>
    /// <param name="filterName">The name of the file type filter.</param>
    /// <param name="patterns">The file patterns to show in the dialog.</param>
    /// <returns>A task that resolves to the chosen file paths, or <see langword="null" /> if none were chosen.</returns>
    Task<List<string>?> OpenFilesPickerAsync(string title, string filterName, string[] patterns);

    /// <summary>
    ///     Opens a dialog to choose a folder.
    /// </summary>
    /// <param name="title">The title of the dialog.</param>
    /// <returns>A task that resolves to the chosen folder path, or <see langword="null" /> if none was chosen.</returns>
    Task<string?> OpenFolderPickerAsync(string title);
}
