using System.Threading.Tasks;
using Modrinth.Models;
using Tavstal.SaplingLauncher.Desktop.Services.Content;
using Tavstal.SaplingLauncher.Desktop.Services.Content.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Services.Presentation.Abstractions;

namespace Tavstal.SaplingLauncher.Desktop.Models.DTOs.Modpack;

/// <summary>
///     Holds a modpack that can be imported from Modrinth.
/// </summary>
public class ModPackPreview
{
    /// <summary>
    ///     Gets or sets the Modrinth project id.
    /// </summary>
    public string ProjectId { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the modpack name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the short description of the modpack.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the cached icon image.
    /// </summary>
    public BitmapEntry Icon { get; set; } = new(null, null);

    /// <summary>
    ///     Gets or sets the Minecraft versions the modpack supports.
    /// </summary>
    public string[] GameVersions { get; set; } = [];

    /// <summary>
    ///     Gets or sets the modpack categories.
    /// </summary>
    public string[] Tags { get; set; } = [];

    /// <summary>
    ///     Builds a preview from a Modrinth project.
    /// </summary>
    /// <param name="project">The Modrinth project to read.</param>
    /// <param name="metaCacheService">The service that reads cached images.</param>
    /// <param name="bitmapService">The service that loads images.</param>
    /// <returns>A preview with the project details and icon.</returns>
    public static async Task<ModPackPreview> FromModrinthProjectAsync(Project project,
        IMetaCacheService metaCacheService, IBitmapService bitmapService)
    {
        BitmapEntry icon;
        if (string.IsNullOrEmpty(project.IconUrl))
            icon = await bitmapService.GetBitmapAsync("avares://SaplingLauncher/Assets/Images/default_world.png", 35);
        else
        {
            var localIcon = await metaCacheService.GetImageAsync(project.IconUrl);
            if (localIcon == null)
                icon = await bitmapService.GetBitmapAsync("avares://SaplingLauncher/Assets/Images/default_world.png",
                    35);
            else
                icon = localIcon;
        }

        return new ModPackPreview
        {
            ProjectId = project.Id,
            Name = project.Title,
            Description = project.Description,
            Icon = icon,
            GameVersions = project.GameVersions,
            Tags = [.. project.Categories]
        };
    }

    /// <summary>
    ///     Releases the cached icon image.
    /// </summary>
    /// <param name="bitmapService">The service that owns loaded images.</param>
    public void Dispose(IBitmapService bitmapService)
    {
        Icon.Dispose(bitmapService);
    }
}
