using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Tavstal.SaplingLauncher.Desktop.Models.DTOs.Config;

public class SandboxConfig
{
    public SandboxConfig()
    {
        Enable = false;
        AllowDownloadDirAccess = false;
        AllowDocumentsDirAccess = false;
        CustomPaths = [];
    }

    public SandboxConfig(bool enable, bool allowDownloadDirAccess, bool allowDocumentsDirAccess, List<string> customPaths)
    {
        Enable = enable;
        AllowDownloadDirAccess = allowDownloadDirAccess;
        AllowDocumentsDirAccess = allowDocumentsDirAccess;
        CustomPaths = customPaths;
    }

    [JsonPropertyName("enable")]
    public bool Enable { get; set; }

    [JsonPropertyName("allowDownloadDirAccess")]
    public bool AllowDownloadDirAccess { get; set; }

    [JsonPropertyName("allowDocumentsDirAccess")]
    public bool AllowDocumentsDirAccess { get; set; }

    [JsonPropertyName("customPaths")]
    public List<string> CustomPaths { get; set; }
}
