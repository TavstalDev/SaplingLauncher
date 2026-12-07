using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Tavstal.SaplingLauncher.Desktop.Models.Config.Launcher;

/// <summary>
///     Holds sandbox settings for launched game instances.
/// </summary>
public partial class SandboxConfigModel : ObservableObject
{
    /// <summary>
    ///     Creates a new instance with default settings.
    /// </summary>
    public SandboxConfigModel()
    {
        Enable = false;
        AllowDownloadDirAccess = false;
        AllowDocumentsDirAccess = false;
        CustomPaths = [];
    }

    /// <summary>
    ///     Creates a new instance with the given settings.
    /// </summary>
    /// <param name="enable">Whether the sandbox is enabled.</param>
    /// <param name="allowDownloadDirAccess">Whether the Downloads folder can be accessed.</param>
    /// <param name="allowDocumentsDirAccess">Whether the Documents folder can be accessed.</param>
    /// <param name="customPaths">The extra paths that can be accessed.</param>
    public SandboxConfigModel(bool enable, bool allowDownloadDirAccess, bool allowDocumentsDirAccess, ObservableCollection<string> customPaths)
    {
        Enable = enable;
        AllowDownloadDirAccess = allowDownloadDirAccess;
        AllowDocumentsDirAccess = allowDocumentsDirAccess;
        CustomPaths = customPaths;
    }

    /// <summary>
    ///     Gets or sets a value that indicates whether the sandbox is enabled.
    /// </summary>
    [ObservableProperty]
    public partial bool Enable { get; set; }

    /// <summary>
    ///     Gets or sets a value that indicates whether the Downloads folder can be accessed.
    /// </summary>
    [ObservableProperty]
    public partial bool AllowDownloadDirAccess { get; set; }

    /// <summary>
    ///     Gets or sets a value that indicates whether the Documents folder can be accessed.
    /// </summary>
    [ObservableProperty]
    public partial bool AllowDocumentsDirAccess { get; set; }

    /// <summary>
    ///     Gets or sets the extra paths that can be accessed.
    /// </summary>
    public ObservableCollection<string> CustomPaths { get; set; }
}
