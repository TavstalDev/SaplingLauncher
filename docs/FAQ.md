# FAQ

## Is Sapling Launcher free?

Yes. It is free and open-source software licensed under [GPL-3.0](../LICENSE). It is not affiliated with Mojang AB or
Microsoft.

## Which platforms are supported?

Windows, Linux, and macOS. A graphical desktop session is required; there is no CLI mode. See
[Installation](Installation.md).

## Do I need Java installed?

Not to run the launcher. Java is needed to play Minecraft. The launcher detects compatible installations and can offer
to download one when an instance is launched. You can also set a Java path globally or per instance. See
[Java requirements](Getting-Started.md#java-requirements).

## Where are my instances and settings stored?

Installed builds use an OS-specific application directory (for example `~/.local/share/.saplingLauncher` on Linux);
portable and source builds use the directory they were started from. Settings, accounts, instances, and caches live
there. Launcher logs stay in `logs/` under the working directory. See
[Data location](Installation.md#data-location).

## Can I play offline?

Yes. Add an offline account with a username, then launch an instance with that account selected. See
[Offline accounts](Accounts.md#offline-accounts).

## Can I install mods, resource packs, and shader packs?

Yes. Use the download action on the corresponding instance page to search Modrinth. Content is filtered by mod loader
and Minecraft version, and dependencies are shown before installation. See [Resources](Resources.md).

## Is CurseForge supported?

Partially. CurseForge manifests and export structures are handled, but downloading CurseForge mods requires a
server-side API that is not available yet. See [known limitations](Troubleshooting.md#known-limitations).

## Why doesn't the launcher check for updates?

Update checks apply to installed builds only; portable and source builds are skipped. The check also depends on the
interval configured in [Settings](Settings.md#launcher-tab). See [Automatic updates](Launcher-Features.md#automatic-updates).

## Why does a second launch do nothing?

Only one launcher instance can run at a time. A second launch exits immediately without a message.

## Can I change the language?

Only English is bundled and working at the moment. The translation infrastructure exists, but language switching is not fully wired up. See [Localization](Localization.md).

## How do I report a problem?

Include your OS, launcher version, reproduction steps, and the relevant `logs/latest.log` excerpt in a
[GitHub issue](https://github.com/TavstalDev/SaplingLauncher/issues). Remove sensitive data before sharing logs. See [Troubleshooting](Troubleshooting.md).
