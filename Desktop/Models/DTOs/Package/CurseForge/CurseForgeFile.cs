using System.Text.Json.Serialization;

namespace Tavstal.SaplingLauncher.Desktop.Models.DTOs.Package.CurseForge;

/// <summary>
///     Refers to one mod file in a CurseForge modpack.
/// </summary>
public class CurseForgeFile
{
    /// <summary>
    ///     Gets or sets the id of the mod file.
    /// </summary>
    [JsonPropertyName("fileID")]
    public ulong FileId { get; set; }

    /// <summary>
    ///     Gets or sets the id of the mod project.
    /// </summary>
    [JsonPropertyName("projectID")]
    public ulong ProjectId { get; set; }

    /// <summary>
    ///     Gets or sets whether this mod must be installed.
    /// </summary>
    [JsonPropertyName("required")]
    public bool Required { get; set; }
}
