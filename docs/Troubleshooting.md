# Troubleshooting

Most problems can be diagnosed from the launcher log and the data directory. If you report an issue, include the
relevant log excerpt and your platform.

## Data directory reference

Installed builds store data in an OS-specific application directory; portable and source builds use the process working
directory. See [Data location](Installation.md#data-location) for the exact paths.

| Path | Contents |
|---|---|
| `config.json` | Launcher settings. |
| `accounts.json` | Accounts and selected account. |
| `instances.json` | Instance definitions. |
| `meta.json` | Modrinth metadata cache index. |
| `cache/github_cache.json` | Cached GitHub releases used for patch notes. |
| `cache/javaMirrors.json` | Java download mirrors. |
| `cache/skins/`, `cache/capes/` | Skin and cape images. |
| `<instance>/logs/latest.log` | Game log for a Minecraft instance. |
| `<instance>/resources.json` | Mod/resource/shader metadata for an instance. |

Launcher logs are always written to `logs/` relative to the **process working directory**, even for installed builds:
`logs/latest.log` is the current log and older logs are kept as `logs/*.log.gz`. Encryption keys live in
`<appDir>/.keys`; see [Token storage](Accounts.md#token-storage).

## Launcher log

`logs/latest.log` records startup validation, downloads, and service errors. At every startup, an existing `latest.log`
is renamed to `logs/yyyy-MM-dd_HH-mm-ss.log`, compressed to `.gz`, and the original is removed. Log level is `Debug` in
debug builds and `Information` in release builds.

Game logs are separate: the in-app instance log view tails `<instance>/logs/latest.log`. Older game logs are also
compressed. Only `latest.log` is followed while the game runs.

## Settings seem to reset

Portable builds tie their data to the working directory they were started from. Launching the same binary from a
shortcut, a terminal, and a different folder creates separate `config.json`, accounts, and instances. Installed builds
use a single OS-specific application directory instead. Check the paths in
[Settings](Settings.md#launcher-tab).

Unreadable JSON files are renamed to `<name>.json.bak` and recreated with defaults. If settings disappear unexpectedly,
check for `.bak` files and restore the data you need.

## Startup fails

Startup validation covers directories, accounts, manifests, and caches. A failure stops before the main window opens and
shows a translated status message. Check `logs/latest.log` for entries such as:

- `Failed to validate data folder` — the launcher cannot create or write one of the configured directories.
- `Failed to validate accounts` — saved account tokens could not be refreshed or decrypted; the encryption key
  directory may have been removed.
- Missing manifest warnings — the launcher logs these and continues; delete the affected file under `manifests/` and
  restart to force a fresh download.

## Updates are not offered

Automatic update checks happen only for installed builds because portable/source builds report as "not installed". The
check also honors the configured interval in [Settings](Settings.md#launcher-tab). Release packaging is handled by the
build-and-release workflow; see [Development](Development.md#release-packaging).

## Java problems

- If no compatible Java installation is found, the launcher offers to download one into the configured Java directory
  using `cache/javaMirrors.json`.
- If you set a Java path explicitly, its major version must match the Minecraft version's requirement; an error is shown when it does not.
- The launcher searches the configured Java directory and standard system locations, caching discovery results for a
  short time. Restart the launcher after installing Java system-wide.

## Linux rendering issues

The current build uses Avalonia's automatic platform detection. If GPU rendering misbehaves, use your environment or driver settings to force software rendering.

## Known limitations

- **Unmanaged memory usage**: The launcher's native/unmanaged memory footprint is higher than desired. It has been
  reduced as far as practical, but Avalonia's dependencies (notably Skia and the platform rendering backends) set a floor
  that the launcher cannot get below on its own. Suggestions for reducing it further are welcome.
- **Markdown renderer memory leak**: The Markdown renderer (`MarkView.Avalonia`) leaks memory because of the way it
  handles bitmaps. The maintainer is working on fixing this or replacing the library with an alternative.
- CurseForge support is incomplete: importing does not download CurseForge mods, and export covers metadata and
  overrides rather than full dependency resolution. A server-side API is needed for full support.
- The instance group selected during custom creation is not persisted.
- Export reports success with a data value that the dialog treats as an error, so an export may appear to fail even when files were written.
- Only English translations are functional; language switching is not wired up yet.
- The light theme palette has been refined but is still being worked on, as is the Java version selector width.
- The updater has not been tested across Windows, Linux, and macOS.
- A 3D skin preview is not implemented.
- Discord Rich Presence has no opt-out setting.
- The in-app instance log view follows only `latest.log` and displays at most 1000 lines.

## Still stuck

Open an issue on the [GitHub repository](https://github.com/TavstalDev/KonkordLauncher/issues) with your OS, launcher
version, steps to reproduce, and the relevant `logs/latest.log` excerpt. Remove account tokens or other sensitive data before sharing logs. 
