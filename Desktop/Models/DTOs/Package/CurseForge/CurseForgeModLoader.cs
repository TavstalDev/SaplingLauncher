using System.Text.Json.Serialization;

namespace Tavstal.SaplingLauncher.Desktop.Models.DTOs.Package.CurseForge;

/// <summary>
///     Describes a mod loader in a CurseForge modpack.
/// </summary>
public class CurseForgeModLoader
{
    /// <summary>
    ///     Gets or sets the mod loader id, for example <c>forge-43.2.0</c>.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets whether this is the main mod loader.
    /// </summary>
    [JsonPropertyName("primary")]
    public bool IsPrimary { get; set; }
}
