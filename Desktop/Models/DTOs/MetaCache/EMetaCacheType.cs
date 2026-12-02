namespace Tavstal.SaplingLauncher.Desktop.Models.DTOs.MetaCache;

/// <summary>
///     Represents the type of metadata cached by the launcher.
/// </summary>
public enum EMetaCacheType
{
    /// <summary>
    ///     Cached image data.
    /// </summary>
    Image = 0,

    /// <summary>
    ///     Cached search result data.
    /// </summary>
    SearchResult = 1,

    /// <summary>
    ///     Cached project metadata.
    /// </summary>
    Project = 2,

    /// <summary>
    ///     Cached version metadata.
    /// </summary>
    Version = 3
}
