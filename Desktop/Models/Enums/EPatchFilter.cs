namespace Tavstal.SaplingLauncher.Desktop.Models.Enums;

/// <summary>
///     Chooses which patch notes to show.
/// </summary>
public enum EPatchFilter
{
    /// <summary>
    ///     Shows all patch notes.
    /// </summary>
    All = 0,

    /// <summary>
    ///     Shows only stable releases.
    /// </summary>
    Stable = 1,

    /// <summary>
    ///     Shows only snapshots, which are early builds.
    /// </summary>
    Snapshot = 2
}
