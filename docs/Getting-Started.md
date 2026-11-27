# Getting started

This guide walks through a typical first run. For installation details, see [Installation](Installation.md).

## 1. Start the launcher

On startup, the launcher:

1. Detects the screen resolution and loads settings, applying the configured theme.
2. Creates any missing data directories and extracts bundled icons when needed.
3. Validates saved accounts, refreshing expired Microsoft tokens.
4. Downloads or refreshes the Minecraft/Fabric/Forge/NeoForge/Quilt manifests.
5. Locates installed Java versions.
6. Refreshes cached patch notes, skins, and capes.
7. Checks for a launcher update when automatic updates are enabled.
8. Opens the main window.

Progress and validation failures are shown in the startup window. Details are written to `logs/latest.log`; see
[Troubleshooting](Troubleshooting.md#startup-fails).

Only one copy of the launcher can run at a time. Starting a second copy exits immediately without a message.

## 2. Add an account

Open the Accounts window to add either:

- a **Microsoft account**, using a device code (with QR code) or a browser redirect, or
- an **offline account** with a username of up to 16 characters.

An account must be selected before an instance can be launched. See [Accounts and skins](Accounts.md).

## 3. Create an instance

On the Play/Instances page, use the create-instance flow to add one of:

- a **custom** Vanilla, Forge, Fabric, NeoForge, or Quilt instance,
- an instance from a **Modrinth modpack**, or
- an **imported** `.mrpack` or CurseForge package.

See [Instances](Instances.md#creating-an-instance) for the full workflow.

## 4. Launch Minecraft

Select the instance and choose Launch. The launcher installs any missing game files, resolves the required Java version,
starts the game, and follows `<instance>/logs/latest.log` so the in-app log view stays current. You can stop the game
from the instance menu; see [Launching an instance](Instances.md#launching-an-instance).

## 5. Add content

Use the download action on an instance's Mods, Resource Packs, or Shader Packs page to search Modrinth and install
content into that instance. See [Mods, resource packs, and shader packs](Resources.md).

## Java requirements

Each Minecraft version declares the Java major version it needs; the launcher falls back to Java 8 when the version
metadata has no value. When an instance has no Java path set, the launcher:

1. Looks for a compatible installed Java version in the configured Java directory and common system locations.
2. Asks whether to download Java if no compatible installation is found.
3. Saves the chosen Java path to the instance for future launches.

You can set a Java path globally in [Settings](Settings.md#java-tab) or override it per instance in
[instance settings](Instances.md#editing-an-instance). If a path is set explicitly, its major version must match the
version Minecraft requires.

## Where to go next

- [Instances](Instances.md)
- [Settings](Settings.md)
- [Troubleshooting](Troubleshooting.md)
