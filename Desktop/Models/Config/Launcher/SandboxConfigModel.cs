using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Tavstal.SaplingLauncher.Desktop.Models.Config.Launcher;

public partial class SandboxConfigModel : ObservableObject
{
    public SandboxConfigModel()
    {
        Enable = false;
        AllowDownloadDirAccess = false;
        AllowDocumentsDirAccess = false;
        CustomPaths = [];
    }

    public SandboxConfigModel(bool enable, bool allowDownloadDirAccess, bool allowDocumentsDirAccess, ObservableCollection<string> customPaths)
    {
        Enable = enable;
        AllowDownloadDirAccess = allowDownloadDirAccess;
        AllowDocumentsDirAccess = allowDocumentsDirAccess;
        CustomPaths = customPaths;
    }

    [ObservableProperty]
    public partial bool Enable { get; set; }

    [ObservableProperty]
    public partial bool AllowDownloadDirAccess { get; set; }

    [ObservableProperty]
    public partial bool AllowDocumentsDirAccess { get; set; }

    public ObservableCollection<string> CustomPaths { get; set; }
}
