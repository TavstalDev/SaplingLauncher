namespace Tavstal.SaplingLauncher.Desktop.Models.DTOs.Modpack;

/// <summary>
///     Holds one version of a modpack.
/// </summary>
public class ModPackVersion
{
    /// <summary>
    ///     Gets or sets the version id.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the version name shown to the user.
    /// </summary>
    public string Name { get; set; } = string.Empty;
}
