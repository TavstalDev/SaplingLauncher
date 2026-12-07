using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Tavstal.SaplingLauncher.Desktop.Models.DTOs.Config;

/// <summary>
///     Holds sandbox settings for launched game instances.
/// </summary>
public class SandboxConfig
{
    /// <summary>
    ///     Creates a new instance with default values.
    /// </summary>
    public SandboxConfig()
    {
        Enable = false;
        AllowDownloadDirAccess = false;
        AllowDocumentsDirAccess = false;
        CustomPaths = [];
    }

    /// <summary>
    ///     Creates a new instance with the given values.
    /// </summary>
    /// <param name="enable">Whether the sandbox is enabled.</param>
    /// <param name="allowDownloadDirAccess">Whether the Downloads folder can be accessed.</param>
    /// <param name="allowDocumentsDirAccess">Whether the Documents folder can be accessed.</param>
    /// <param name="customPaths">The extra paths that can be accessed.</param>
    public SandboxConfig(bool enable, bool allowDownloadDirAccess, bool allowDocumentsDirAccess, List<string> customPaths)
    {
        Enable = enable;
        AllowDownloadDirAccess = allowDownloadDirAccess;
        AllowDocumentsDirAccess = allowDocumentsDirAccess;
        CustomPaths = customPaths;
    }

    /// <summary>
    ///     Gets or sets a value that indicates whether the sandbox is enabled.
    /// </summary>
    [JsonPropertyName("enable")]
    public bool Enable { get; set; }

    /// <summary>
    ///     Gets or sets a value that indicates whether the Downloads folder can be accessed.
    /// </summary>
    [JsonPropertyName("allowDownloadDirAccess")]
    public bool AllowDownloadDirAccess { get; set; }

    /// <summary>
    ///     Gets or sets a value that indicates whether the Documents folder can be accessed.
    /// </summary>
    [JsonPropertyName("allowDocumentsDirAccess")]
    public bool AllowDocumentsDirAccess { get; set; }

    /// <summary>
    ///     Gets or sets the extra paths that can be accessed.
    /// </summary>
    [JsonPropertyName("customPaths")]
    public List<string> CustomPaths { get; set; }
}
