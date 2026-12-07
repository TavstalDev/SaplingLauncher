# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

> Corresponds to the 2.0.0 development cycle.

### Added

- **Service-oriented architecture**: Introduced injectable services for HTTP operations, launcher storage, metadata
  caching, manifests, library downloads, package handling, validation, localization, Java management, authentication,
  skins, instance installation/launch, updates, dialogs, file picking, window/screen management, Discord Rich Presence,
  event aggregation and bitmap handling.
- **Microsoft authentication**: Browser-redirect and device-code sign-in flows with automatic token refresh and Mojang
  profile fetching.
- **Skin and cape support**: Mojang skin/cape services, skin selection UI and a simplified skin directory structure.
- **Modrinth integration**: Mod, resource pack and shader pack browsing, version retrieval, download, installation and
  review windows with progress reporting and cancellation support.
- **CurseForge groundwork**: Manifest/file models and package handling structures (full support is still in progress).
- **Modpack support**: `ModPackPreview` and `ModPackVersion` models, category filtering, filtered modpack versions and
  an improved instance creation flow.
- **Instance management**: Instance import/export, an instance version selector dialog, an instance menu, and dedicated
  pages for Mods, ShaderPacks, Servers, ResourcePacks, Logs and Worlds.
- **Jar mods**: A new "Jar Mods" tab in the instance editor with search, enable/disable, add, remove, move up/down and
  open-folder actions. Jar mod state is saved in the instance `jar-mods/config.json` file, and English labels were added
  for the tab and file selection.
- **Custom window chrome**: `CustomTitleBar` and `WindowResizer` controls with theme styles.
- **Markdown rendering**: `MarkdownViewer` (MarkView.Avalonia) replaces `HtmlLabel` for patch notes, modpack
  descriptions and resource details.
- **Localization**: YAML-based translation files, a translation service with design-time support, culture normalization
  and a new English locale.
- **Ahead-of-time compilation**: `System.Text.Json` source-generated contexts, trimming annotations and AOT publish
  configuration.
- **JSON serialization**: Registered `List<string>` and `Dictionary<string, bool>` in the common source-generated JSON
  context.
- **Caching**: Memory cache expiration, bitmap entry tracking and a centralized `IBitmapService` with configurable
  decode widths.
- **Downloads**: Parallel file downloads with SHA1 integrity verification, byte/task progress reporting and
  cancellation.
- **Application lifecycle**: Single-instance enforcement via a mutex, async service initialization
  (`IAsyncInitializable`) and a `NoopHostLifetime` for headless scenarios.
- **Utilities**: `MemoryHelper`, `ReactiveHelper`, `BitmapSizes`, `IEventService` for theme/instance changes, and a
  custom asynchronous logger with exception details.
- **Project infrastructure**: Build/test and release workflows, Dependabot configuration with labels, a label-sync
  workflow, and this changelog (added to the solution as a solution item).
- **Snapshot builds**: A GitHub Actions workflow that builds Windows and Linux snapshot packages with Velopack and
  publishes them as releases with generated release notes.
- **Tests**: An NUnit test project (`Tests/Tests.csproj`) with coverlet and the NUnit adapter, registered in the
  solution.
- **Portable detection**: `IUpdateService.IsPortable()` reports whether the launcher is installed, used to choose
  storage locations and skip update checks for portable builds.
- **Sandbox settings**: Sandbox configuration models and a settings tab for file access limits of launched instances,
  including localization strings.

### Changed

- Upgraded the target framework to **.NET 10** and Avalonia to the 12.x release line, along with related packages
  (ReactiveUI.Avalonia, MarkView, BeaconSDK, Velopack, Microsoft.Extensions.* 11.0 and others).
- Updated BeaconSDK and related SDK/HTTP packages, and refreshed GitHub Actions used by the workflows.
- Debug builds now use a version string that includes the short Git commit hash.
- Split `MainWindow` into multiple pages and reorganized the main view into page containers; `PlayPage` now uses
  `ItemsRepeater` and a uniform grid layout.
- Replaced `WrapPanel` button layouts with `Grid` for improved responsiveness, and applied updated button-wrapper,
  list-box and theme styles.
- Restructured the edit instance window and page layouts for a cleaner structure.
- Consolidated the codebase into the `Desktop` project; removed the separate `Common` and `Core` projects and
  reorganized service/model namespaces into layers.
- Migrated from static helper classes to dependency-injected service abstractions throughout the application.
- Moved service interfaces into `Abstractions` namespaces and switched instance process handling to `BeaconProcess`.
- Replaced `Newtonsoft.Json` with `System.Text.Json` for better AOT support; added source generation contexts for
  serialization.
- Switched observable properties to partial properties and added `ReactiveUI.Binding` to view models for improved data
  binding.
- Refactored translation loading and renamed the translation namespace; normalized culture-sensitive values.
- Improved resource and memory management: explicit `IDisposable` implementations, bitmap disposal, and garbage
  collection on window open/close.
- Configured X11 platform options for software rendering and removed unused rendering options.
- Reduced the maximum parallel download count and increased JSON write retry delays for reliability.
- Added locking and cancellation support to meta-cache and JSON file operations.
- Applied `.editorconfig` rules across the codebase and completed the missing XML documentation for enums, account
  and configuration models, interfaces, view models and tests.
- Enhanced progress text reporting in `ProgressWindow` and `AccountsWindow` via the translation service.
- Installed builds now keep configuration, accounts, instances, and the metadata cache in an OS-specific application
  directory; portable builds continue to use the working directory. Launcher logs remain in the working directory.
- Refined the light theme color palette and ListBox/settings text styling.

### Deprecated

- Legacy authentication and skin services, superseded by the new Microsoft authentication and skin/cape services.

### Removed

- Static helpers `HttpHelper`, `ManifestHelper`, `MetaCacheHelper`, `ModrinthHelper`, `LauncherHelper` and
  `MinecraftFileService`, replaced by dedicated services.
- `HtmlLabel`, `HtmlBaseStyle` theme resources and redundant Markdown conversion steps for patch notes, modpack and
  resource descriptions.
- Minimize/maximize window interactions, `skinViewer.html`, and unused X11 rendering options.
- Obsolete projects, classes and `using` directives left over from the previous project structure.

### Fixed

- Race conditions in JSON reading/writing and meta-cache saving, plus progress formatting and translation formatting
  errors.
- Null handling in configuration unsubscribe methods, CurseForge models and string properties; added missing
  `Dispose` implementations.
- Event subscription leaks by unsubscribing from the `Opened` event on close and removing closed log windows in
  `DialogService`.
- Icon path handling for custom URLs with local file fallback, including instance resource icons.
- Default `MinecraftVersion` value ("Any") during initialization and progress strings for download/build operations.
- Closing the progress reporter before handling Java versions during instance installation.
- Screenshot loading/disposal by using `FileInfo` for file sizes and the bitmap service for images.
- Log path usage, Maven coordinate URL parsing, and escaped format strings in localized messages.
- Design-time initialization warnings and nullability issues across models and view models.
- Portable builds now use the Velopack portable flag instead of the installed state when update checks are performed.

### Security

- Automatic account token refreshing and platform-specific secure token storage.
- Randomly generated platform keys on first run, stored in a GUID-named file under the application directory instead of
  hard-coded values.

## [1.0.8872.21250] - 2024-04-16

### Fixed

- Minor fixes.

## [1.0.8872.20548] - 2024-04-16

### Changed

- Translation and launcher-update related changes.

## [1.0.8872.20195] - 2024-04-16

### Added

- Initial tagged release.

[Unreleased]: https://github.com/TavstalDev/SaplingLauncher/compare/1.0.8872.21250...HEAD
[1.0.8872.21250]: https://github.com/TavstalDev/SaplingLauncher/compare/1.0.8872.20548...1.0.8872.21250
[1.0.8872.20548]: https://github.com/TavstalDev/SaplingLauncher/compare/1.0.8872.20195...1.0.8872.20548
[1.0.8872.20195]: https://github.com/TavstalDev/SaplingLauncher/releases/tag/1.0.8872.20195
