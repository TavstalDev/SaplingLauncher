using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Tavstal.SaplingLauncher.Desktop.Models.DTOs.Package.CurseForge;

/// <summary>
///     Holds the game and mod loader settings of a CurseForge modpack.
/// </summary>
public class CurseForgeMinecraft
{
    /// <summary>
    ///     Gets or sets the mod loaders used by the modpack.
    /// </summary>
    [JsonPropertyName("modLoaders")]
    public List<CurseForgeModLoader>? ModLoaders { get; set; }

    /// <summary>
    ///     Gets or sets the Minecraft version.
    /// </summary>
    [JsonPropertyName("version")]
    public string Version { get; set; } = string.Empty;
}
