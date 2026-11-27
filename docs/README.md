# Documentation

Welcome to the KonkordLauncher documentation. The launcher is still a work in progress, so these pages describe the
current behavior of the `2.0.0` codebase and call out known limitations where relevant.

## User guides

- [Installation](Installation.md) — supported platforms, release builds, portable builds, and where data is stored.
- [Getting started](Getting-Started.md) — first launch, adding an account, creating an instance, and launching Minecraft.
- [Instances](Instances.md) — custom instances, modpacks, import/export, editing, and launch behavior.
- [Mods, resource packs, and shader packs](Resources.md) — finding and installing content from Modrinth.
- [Accounts and skins](Accounts.md) — Microsoft/offline accounts, token storage, skins, and capes.
- [Settings](Settings.md) — every option in the settings page and the config file it writes.
- [Launcher features](Launcher-Features.md) — updates, patch notes, Discord Rich Presence, and the About page.
- [Localization](Localization.md) — translation file format and how to add a language.
- [FAQ](FAQ.md) — short answers to common questions.

## Reference

- [Troubleshooting](Troubleshooting.md) — log locations, data directories, startup failures, and known limitations.
- [Development](Development.md) — building from source, project layout, publishing, testing, and contributing.
- [Changelog](../CHANGELOG.md) — notable changes by release.
- [Main README](../README.md) — project overview and feature list.
- [Screenshots](screenshots/) — UI screenshots referenced by the README.

## Terms

| Term | Meaning |
|---|---|
| Instance | A self-contained Minecraft installation with its own version, loader, settings, and game directory. |
| Loader | The mod loader used by an instance: Forge, Fabric, NeoForge, or Quilt. |
| Resource | A mod, resource pack, or shader pack installed into an instance. |
| Application directory | OS-specific directory used by installed builds for data and encryption keys. |
| Data directory | The application directory for installed builds, or the process working directory for portable builds. |
