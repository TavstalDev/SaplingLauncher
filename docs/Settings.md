# Settings

Settings are saved in `config.json` in the [launcher data directory](Installation.md#data-location). Changes on the
settings pages are saved automatically. The settings page has four tabs.

## Launcher tab

| Option | Description |
|---|---|
| Automatic updates | Check for launcher updates at startup (installed builds only). |
| Update interval | Hours between update checks; the UI allows 1–8760 and the value is clamped to at least 1 hour. |
| Language | Interface language. Currently only English is available. |
| Theme | Light or dark interface theme. |

The tab also contains editable paths with folder pickers for these directories, all created at startup if missing.
Defaults are relative to the [data directory](Installation.md#data-location): the application directory for installed
builds, or the process working directory for portable builds.

| Setting | Default |
|---|---|
| Assets | `<data directory>/assets` |
| Cache | `<data directory>/cache` |
| Icons | `<data directory>/icons` |
| Instances | `<data directory>/instances` |
| Java | `<data directory>/java` |
| Libraries | `<data directory>/libraries` |
| Manifests | `<data directory>/manifests` |
| Translations | `<data directory>/translations` |
| Versions | `<data directory>/versions` |

Changing these paths changes where the launcher looks for data. Existing files are not moved automatically.

## Minecraft tab

| Option | Default |
|---|---|
| Start maximized | Off |
| Window width / height | 1280 × 720 |
| Close launcher when game starts | Off |
| Close launcher when game exits | Off |

## Java tab

| Option | Default |
|---|---|
| Minimum memory | 1024 MB |
| Maximum memory | 4096 MB |
| PermGen | 128 MB |
| Java path | Empty (auto-detect) |
| JVM arguments | Empty |

If minimum memory is set above maximum memory, the launcher lowers the minimum to match. An explicitly configured Java
path must match the major version required by the Minecraft version being launched; see
[Java requirements](Getting-Started.md#java-requirements).

## Misc tab

- Pre-launch, wrapper, and post-exit commands.
- Custom GLFW and OpenAL library paths (only applied when the files exist).
- Feral GameMode and MangoHUD toggles (Linux only).
- Dedicated GPU option.

Per-instance equivalents of the Minecraft, Java, and miscellaneous options are available in
[instance settings](Instances.md#editing-an-instance), including custom environment variables.

## Config file

`config.json` contains four sections (`launcher`, `minecraft`, `java`, `misc`) plus a cache refresh date. If the file is
unreadable, the launcher preserves it as `config.json.bak` and writes fresh defaults; see
[Troubleshooting](Troubleshooting.md#settings-seem-to-reset).
