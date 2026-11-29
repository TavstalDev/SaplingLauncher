using System.Text.Json.Serialization;

namespace Tavstal.SaplingLauncher.Desktop.Models.DTOs.Patch;

/// <summary>
///     Holds information about the author of a patch note.
/// </summary>
public class PatchAuthor
{
    /// <summary>
    ///     Gets or sets the author's profile name.
    /// </summary>
    [JsonPropertyName("login")]
    public string Login { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the link to the author's profile.
    /// </summary>
    [JsonPropertyName("html_url")]
    public string Url { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the link to the author's profile image.
    /// </summary>
    [JsonPropertyName("avatar_url")]
    public string AvatarUrl { get; set; } = string.Empty;
}
