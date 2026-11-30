using DiscordRPC;
using Tavstal.SaplingLauncher.Desktop.Models.Enums;

namespace Tavstal.SaplingLauncher.Desktop.Services.Presentation.Abstractions;

/// <summary>
///     Updates the Discord Rich Presence of the launcher.
/// </summary>
public interface IDiscordPresenceService
{
    /// <summary>
    ///     Sets the activity text that Discord shows for the launcher.
    /// </summary>
    /// <param name="state">The state that Discord should show.</param>
    /// <param name="timestamps">The optional start or end time.</param>
    void Update(ERpcState state, Timestamps? timestamps = null);

    /// <summary>
    ///     Clears the Discord activity.
    /// </summary>
    void Clear();
}
