namespace Tavstal.SaplingLauncher.Desktop.Models.Enums;

/// <summary>
///     Shows what the user is doing in the launcher for Discord Rich Presence.
/// </summary>
public enum ERpcState
{
    /// <summary>
    ///     The launcher is starting.
    /// </summary>
    Starting = 0,

    /// <summary>
    ///     The user is browsing the launcher.
    /// </summary>
    Browsing = 1,

    /// <summary>
    ///     The user is creating an instance.
    /// </summary>
    Creating = 2,

    /// <summary>
    ///     The user is editing an instance.
    /// </summary>
    Editing = 3
}
