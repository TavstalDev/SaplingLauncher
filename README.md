<div align="center">
  <img src="Desktop/Assets/Images/Logos/title_1080.png" alt="Sapling Launcher" width="320" />
</div>

# Sapling Launcher

![Release (latest by date)](https://img.shields.io/github/v/release/TavstalDev/SaplingLauncher?style=plastic-square&label=latest%20version)
![Workflow Status](https://img.shields.io/github/actions/workflow/status/TavstalDev/SaplingLauncher/snapshot.yml?branch=stable&label=release)
![Snapshot](https://img.shields.io/github/actions/workflow/status/TavstalDev/SaplingLauncher/snapshot.yml?branch=snapshot&label=snapshot)
![License](https://img.shields.io/github/license/TavstalDev/SaplingLauncher?style=plastic-square)
![Downloads](https://img.shields.io/github/downloads/TavstalDev/SaplingLauncher/total?style=plastic-square)
![Issues](https://img.shields.io/github/issues/TavstalDev/SaplingLauncher?style=plastic-square)

> Work in progress. See the [documentation](docs/README.md) and the [changelog](CHANGELOG.md) for more details.

## Table of Contents

- [Description](#description)
- [Features](#features)
- [Screenshots](#screenshots)
- [Installation](#installation)
- [Disclaimer](#disclaimer)
- [Credits](#credits)
- [License](#license)
- [Documentation](docs/README.md)
- [Changelog](CHANGELOG.md)

## Description

Sapling Launcher is a free and open-source Minecraft launcher written in C# with .NET 10 and Avalonia UI. It is designed to be lightweight, fast, and user-friendly, providing a seamless experience for launching and managing Minecraft instances across Windows, Linux, and macOS.

## Features

- **Multi-platform support**: Runs on Windows, Linux, and macOS.
- **Lightweight**: Minimal resource usage, including configurable caching and memory cleanup, for smooth performance.
- **User-friendly interface**: Custom window chrome and an intuitive layout for managing Minecraft instances.
- **Instance management**: Create, edit, import, export, and delete multiple instances with different configurations.
- **Modpacks**: Create instances from Modrinth modpacks with category and version selection.
- **Modrinth integration**: Browse, download, and install mods, resource packs, and shader packs.
- **Mod support**: Easily add and manage mods for your Minecraft instances.
- **Mod loaders**: Support for popular mod loaders like Forge, Fabric, NeoForge, and Quilt.
- **Skins and capes**: Select player skins and capes directly in the launcher.
- **Custom Java versions**: Use different Java versions for different instances.
- **Patch notes**: See what changed directly in the launcher.
- **Localization**: YAML-based translations with design-time support.
- **Automatic updates**: Keep the launcher up-to-date via the built-in update service.
- **Open-source**: Fully open-source, allowing for community contributions and transparency.
- **Secure token storage**: User tokens are securely stored using platform-specific secure storage solutions.

## Screenshots

|                 Instances                    |                     Create instance                      |
|:--------------------------------------------:|:--------------------------------------------------------:|
| ![Instances](docs/screenshots/instances.png) | ![Create instance](docs/screenshots/create-instance.png) |

|                      Accounts                        |                 Skins                 |
|:----------------------------------------------------:|:-------------------------------------:|
| ![Mods and resources](docs/screenshots/accounts.png) | ![Skins](docs/screenshots/skins.png)  |

|                  Settings                  |                      Instance Settings                       |
|:------------------------------------------:|:------------------------------------------------------------:|
| ![Settings](docs/screenshots/settings.png) | ![Instance Settings](docs/screenshots/instance-settings.png) |

## Installation

Download the latest build for your platform from the
[Releases page](https://github.com/TavstalDev/SaplingLauncher/releases) and run the installer. See the
[Installation Guide](docs/Installation.md) for prerequisites, portable builds, and data-location details.

## Disclaimer

Sapling Launcher is an independent project and is **not affiliated with Mojang AB**, Microsoft, or the official Minecraft team in any way.

## Credits

Credits to the following projects and resources:

- **FontAwesome** icons (https://fontawesome.com/)
- **Minecraft Block Icons** (https://minecraft.wiki/)
- **Avalonia UI** (https://avaloniaui.net/)
- **CommunityToolkit.Mvvm** (https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/)
- **ReactiveUI** (https://reactiveui.net/)
- **System.Text.Json** (https://learn.microsoft.com/en-us/dotnet/api/system.text.json)
- **MarkView.Avalonia**
- **Velopack** (https://velopack.io/)
- **YamlDotNet** (https://github.com/aaubry/YamlDotNet)
- **BeaconSDK** (https://github.com/TavstalDev/BeaconSDK/)
- **MinecraftSkinRender** (https://github.com/Coloryr/MinecraftSkinRender)
- **CmlLib.Forge** for references regarding forge versions (https://github.com/CmlLib/CmlLib.Core.Installer.Forge)
- **Modrinth** for their API (https://docs.modrinth.com/)
- **CurseForge** for their API (https://docs.curseforge.com/)
- **Mojang** for making Minecraft (https://www.minecraft.net/en-us)
- **PrismLauncher** for inspiration (https://prismlauncher.org/)

## License

The code of the project is licensed under the GNU General Public License v3.0.

Images and other media assets are licensed under their respective licenses and are not owned by the Sapling Launcher
project.
