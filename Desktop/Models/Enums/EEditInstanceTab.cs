namespace Tavstal.SaplingLauncher.Desktop.Models.Enums;

/// <summary>
///     Tabs available in the "Edit Instance" UI.
/// </summary>
public enum EEditInstanceTab
{
    /// <summary>
    ///     The "Logs" tab: shows the latest log output and a list of log files for the instance.
    /// </summary>
    Logs = 0,

    /// <summary>
    ///     The "Jar Mods" tab: lists jar mods used by the instance.
    /// </summary>
    JarMods = 1,

    /// <summary>
    ///     The "Mods" tab: lists installed mods and allows enabling/disabling, adding or removing mods.
    /// </summary>
    Mods = 2,

    /// <summary>
    ///     The "Resource Packs" tab: lists available resource packs (textures, lang files, etc.) for the instance.
    /// </summary>
    ResourcePacks = 3,

    /// <summary>
    ///     The "Shader Packs" tab: lists shader packs available to the instance and provides download/install controls.
    /// </summary>
    ShaderPacks = 4,

    /// <summary>
    ///     The "Worlds" tab: shows saved worlds for the instance and provides actions such as open, delete or export.
    /// </summary>
    Worlds = 5,

    /// <summary>
    ///     The "Servers" tab: lists configured multiplayer servers for quick join or management.
    /// </summary>
    Servers = 6,

    /// <summary>
    ///     The "Screenshots" tab: displays screenshots saved by the instance with options to view or remove.
    /// </summary>
    Screenshots = 7,

    /// <summary>
    ///     The "Settings" tab: instance-specific settings such as JVM args, memory, window options, and launch options.
    /// </summary>
    Settings = 8
}
