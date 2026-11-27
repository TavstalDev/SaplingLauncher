# Instances

An instance is a self-contained Minecraft installation with its own version, mod loader, settings, and game directory.
Instances are grouped on the Play page; instances without a group appear under "Uncategorized".

## Instance types

| Type | Description |
|---|---|
| Vanilla | Unmodified Minecraft. |
| Forge | Forge mod loader. |
| Fabric | Fabric mod loader. |
| NeoForge | NeoForge mod loader. |
| Quilt | Quilt mod loader. |

All non-Vanilla types are treated as modded instances.

## Creating an instance

The create-instance window has three flows.

### Custom

- Choose a Minecraft version. The version list can include releases, snapshots, old alpha/beta versions, and experiments.
- Choose a loader (Forge, Fabric, NeoForge, or Quilt). Available loader versions are filtered by the selected Minecraft
  version.
- Enter a name. Duplicate names are rejected.
- The game directory is created at `<instances directory>/<instance name>`.

> The group field shown in the custom creation flow is not currently saved with the instance. You can change the group
> later from the instance menu.

### Modpack

Search Modrinth modpacks and filter by categories. After selecting a version, the launcher downloads the modpack file with SHA-1 verification, imports it,
and applies the chosen name and icon. See [Mods, resource packs, and shader packs](Resources.md) for the resource model
used by imported packs.

### Import

Import from a local file or a URL. The file picker accepts `.zip`, `.mrpack`, and `.json`, while import validation
accepts `.zip` and `.mrpack`.

- **Modrinth (`.mrpack`)**: reads `modrinth.index.json`, applies dependencies for `minecraft`, `fabric-loader`,
  `forge`, `neoforge`, and `quilt-loader`, moves `overrides`, downloads client-required files, and records file hashes
  and environment metadata.
- **CurseForge (`.zip`)**: reads `manifest.json` and copies overrides and the icon. Downloading CurseForge mods is not
  implemented yet; see [known limitations](Troubleshooting.md#known-limitations).

## Managing instances

From the Play page you can:

- launch or stop an instance,
- edit settings, rename, change the icon, or change the Minecraft version,
- change the group,
- open the instance directory,
- view instance logs,
- export the instance as a Modrinth or CurseForge package, and
- delete the instance and its game directory after confirmation.

## Exporting

The export dialog scans the instance directory and lets you include `config`, `options.txt`, and `servers.dat` by
default. Choose a provider:

- **Modrinth** writes an `.mrpack` file.
- **CurseForge** writes a `.zip` containing `manifest.json`, `modlist.html`, and overrides.

Existing output files are not overwritten. CurseForge export currently covers metadata and overrides rather than full
dependency resolution.

## Editing an instance

The edit window contains pages for:

- logs,
- mods,
- resource packs,
- shader packs,
- worlds,
- servers,
- screenshots, and
- settings (Minecraft, Java, and miscellaneous options, including environment variables).

Instance logs are read from `<game directory>/logs/latest.log`, capped at 1000 displayed lines, with copy and clear
actions. On the resource pages you can open the target folder or download new content. See
[Resources](Resources.md#enabling-and-disabling-content).

## Launching an instance

When you launch an instance, the launcher:

1. Selects the account: the instance's override account when enabled, otherwise the globally selected account.
2. Builds wrapper commands (including optional GameMode and MangoHUD prefixes on Linux) and custom environment variables.
3. Adds custom GLFW/OpenAL native paths when the configured files exist.
4. Applies window resolution and optional direct server join settings.
5. Installs missing game files for the chosen version and loader.
6. Resolves Java (see [Java requirements](Getting-Started.md#java-requirements)) and starts the process.
7. Follows `latest.log` in the game directory and can open the in-app console while the game runs.

Launcher behavior after start/exit (close the launcher, keep or close the console, show the console on a crash) is
configured in [Settings](Settings.md).
