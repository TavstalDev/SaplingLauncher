# Installation

Sapling Launcher is a graphical desktop application for **Windows, Linux, and macOS**. A desktop session is required;
there is no command-line or headless mode.

## Requirements

- A supported 64-bit desktop operating system (Windows, Linux, or macOS).
- Write access to the launcher's data directory (see [Data location](#data-location)).
- A Java installation is **not** needed to run the launcher itself. Java is resolved when an instance is launched; the
  launcher can detect an existing installation or download a suitable one. See
  [Java requirements](Getting-Started.md#java-requirements).
- For builds from source: the .NET 10 SDK. See [Development](Development.md).

## Installing a release

1. Open the [Releases page](https://github.com/TavstalDev/SaplingLauncher/releases) and download the package for your
   platform.
2. Run the installer and follow the platform's normal installation flow.

Release packages are currently published for Windows and Linux. macOS is supported by the launcher and can be built from
source; see [Development](Development.md#publishing).

Installed builds use [Velopack](Launcher-Features.md#automatic-updates), which enables automatic update checks.

## Portable and source builds

You can also run a portable build or one built from source. The launcher detects whether it was installed with Velopack:
portable builds work normally but skip automatic updates, and keep their data in the directory they are started from.
See [Development](Development.md#publishing) for publish commands.

## Data location

The data directory depends on how the launcher was installed:

- **Installed builds** use an OS-specific application directory (`<appDir>`).
- **Portable and source builds** use the process working directory (`<cwd>`).

| Platform | Application directory (`<appDir>`) |
|---|---|
| Windows | `%LOCALAPPDATA%\.saplingLauncher` |
| Linux | `~/.local/share/.saplingLauncher` |
| macOS | `~/Library/Application Support/saplingLauncher` |

Inside the data directory (abbreviated `<dataDir>` below):

| Path | Purpose |
|---|---|
| `config.json` | Launcher, Minecraft, Java, and miscellaneous settings. |
| `accounts.json` | Saved accounts and the selected account. |
| `instances.json` | Instance definitions. |
| `meta.json` | Modrinth metadata/search cache index. |
| `assets/`, `libraries/`, `versions/`, `manifests/` | Minecraft assets and version metadata. |
| `instances/` | Game directories, one per instance. |
| `cache/` | Patch notes, skins, capes, and Modrinth cache entries. |
| `icons/`, `translations/` | Instance icons and translation files. |
| `java/` | Downloaded Java runtimes. |

The paths above are configurable in [Settings](Settings.md#launcher-tab). Launcher logs are an exception: they are
always written to `logs/` relative to the **process working directory**, even for installed builds.

Encryption keys are generated on first run and stored in `<appDir>/.keys` in a GUID-named file containing JSON. Keep the
file so saved account tokens remain usable; if it is lost, tokens encrypted with it can no longer be decrypted. See
[Accounts](Accounts.md#token-storage).

## Uninstalling

Remove the application through your platform's normal uninstall flow. To remove launcher data as well, delete the data
directory described above and the `<appDir>/.keys` directory. This also removes all instances and saved accounts, so
back up anything you want to keep first.
