using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Tavstal.SaplingLauncher.Desktop.Models.DTOs.Package.CurseForge;

/// <summary>
///     Holds the manifest of a CurseForge modpack.
/// </summary>
public class CurseForgeManifest
{
    /// <summary>
    ///     Gets or sets the person who made the modpack.
    /// </summary>
    [JsonPropertyName("author")]
    public string Author { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the mod files in the modpack.
    /// </summary>
    [JsonPropertyName("files")]
    public List<CurseForgeFile> Files { get; set; } = [];

    /// <summary>
    ///     Gets or sets the kind of manifest.
    /// </summary>
    [JsonPropertyName("manifestType")]
    public string ManifestType { get; set; } = "minecraftModpack";

    /// <summary>
    ///     Gets or sets the format version of the manifest.
    /// </summary>
    [JsonPropertyName("manifestVersion")]
    public int ManifestVersion { get; set; } = 1;

    /// <summary>
    ///     Gets or sets the Minecraft version and mod loaders.
    /// </summary>
    [JsonPropertyName("minecraft")]
    public CurseForgeMinecraft? Minecraft { get; set; }

    /// <summary>
    ///     Gets or sets the modpack name.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the folder with files that replace default files.
    /// </summary>
    [JsonPropertyName("overrides")]
    public string Overrides { get; set; } = "overrides";

    /// <summary>
    ///     Gets or sets the modpack version.
    /// </summary>
    [JsonPropertyName("version")]
    public string Version { get; set; } = string.Empty;
}
