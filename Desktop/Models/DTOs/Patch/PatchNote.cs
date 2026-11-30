using System;
using System.Text.Json.Serialization;

namespace Tavstal.SaplingLauncher.Desktop.Models.DTOs.Patch;

/// <summary>
///     Holds a patch note with a title, content, and URL.
/// </summary>
public class PatchNote
{
    /// <summary>
    ///     Gets or sets the title of the patch note.
    /// </summary>
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    ///     Sets the title from the alternate JSON field.
    /// </summary>
    [JsonPropertyName("tag_name")]
    [JsonInclude]
    public string TitleAlternate
    {
        set => Title = value;
    }

    /// <summary>
    ///     Gets or sets the content of the patch note.
    /// </summary>
    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    ///     Sets the content from the alternate JSON field.
    /// </summary>
    [JsonPropertyName("body")]
    [JsonInclude]
    public string ContentAlternate
    {
        set => Content = value;
    }

    /// <summary>
    ///     Gets or sets the URL with more details.
    /// </summary>
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    /// <summary>
    ///     Sets the URL from the alternate JSON field.
    /// </summary>
    [JsonPropertyName("html_url")]
    [JsonInclude]
    public string UrlAlternate
    {
        set => Url = value;
    }

    /// <summary>
    ///     Gets or sets the author of the patch note.
    /// </summary>
    [JsonPropertyName("author")]
    public PatchAuthor? Author { get; set; }

    /// <summary>
    ///     Gets or sets whether this patch note is for a pre-release.
    /// </summary>
    [JsonPropertyName("prerelease")]
    public bool Prerelease { get; set; }

    /// <summary>
    ///     Gets or sets when the patch note was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }
}
