namespace Tavstal.SaplingLauncher.Desktop.Models.Enums;

/// <summary>
///     Represents the top-level settings tabs in the application's Settings UI.
/// </summary>
public enum ESettingsTab
{
    /// <summary>
    ///     Launcher-specific settings (auto-update, language, theme, directories, etc.).
    /// </summary>
    Launcher = 0,

    /// <summary>
    ///     Minecraft-specific settings (window behavior, close-on-launch/exit, instance defaults).
    /// </summary>
    Minecraft = 1,

    /// <summary>
    ///     Global Java settings (default Java path, memory settings, JVM arguments).
    /// </summary>
    Java = 2,

    /// <summary>
    ///     Sandbox settings (file access limits for launched instances).
    /// </summary>
    Sandbox = 3,

    /// <summary>
    ///     Miscellaneous settings (custom commands, native libraries, performance toggles, preferences).
    /// </summary>
    Misc = 4
}
