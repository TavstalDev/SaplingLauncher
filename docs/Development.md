# Development

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (the project targets `net10.0`).
- A NuGet connection for package restore; there is no checked-in `nuget.config` or `global.json`.
- No workloads are required. An IDE with Avalonia support is optional but useful for editing XAML.

The application uses Avalonia 12, CommunityToolkit.Mvvm, ReactiveUI, MarkView.Avalonia, Modrinth.Net, Velopack, and
BeaconSDK. Debug builds include Avalonia developer tools and the `AvaloniaUI.DiagnosticsSupport` package.

## Build and run

From the repository root:

```bash
dotnet restore SaplingLauncher.sln
dotnet build SaplingLauncher.sln -c Release
dotnet run --project Desktop/Desktop.csproj
```

The executable is named `SaplingLauncher`. Running from source uses the current working directory as the
[data directory](Installation.md#data-location), so start it from a writable location.

## Project layout

| Path | Contents |
|---|---|
| `Desktop/Program.cs` | Entry point, single-instance mutex, logging, BeaconSDK configuration, dependency injection. |
| `Desktop/App.axaml`, `App.axaml.cs` | Avalonia application, theme handling, shutdown cleanup. |
| `Desktop/Views/` | Windows, pages, dialogs, and their view models. |
| `Desktop/Services/` | HTTP, storage, content, localization, instances, presentation, startup, and update services. |
| `Desktop/Models/` | Instance, account, configuration, and DTO models. |
| `Desktop/Assets/` | Fonts, icons, images, and translation files. |
| `Desktop/Styles/` | Controls, templates, themes, and page styles. |
| `Desktop/Desktop.csproj` | Project settings and package references. |

The solution contains a single project. Earlier `Common` and `Core` projects were removed and their code consolidated
into `Desktop`.

## Publishing

`PublishSingleFile` and `SelfContained` are enabled in the project file, but no runtime identifier is declared, so pass
one explicitly:

```bash
dotnet publish Desktop/Desktop.csproj -c Release -r win-x64
dotnet publish Desktop/Desktop.csproj -c Release -r linux-x64
dotnet publish Desktop/Desktop.csproj -c Release -r osx-arm64
```

Add `-p:PublishAot=true` only if you are experimenting with NativeAOT; the project currently has `IsAotCompatible`
set to `false`, so AOT is not a supported default.

Published builds start with empty configuration. Installed builds create their data directories in the OS-specific
application directory; portable builds use the working directory. See
[Installation](Installation.md#data-location).

## Release packaging

The `release.yml` workflow runs on pushes to `stable` and on manual dispatch. It reads the version from
`Desktop/Desktop.csproj`, runs the tests, publishes self-contained single-file builds for `win-x64` and `linux-x64`,
packages them with Velopack (`vpk`), uploads the artifacts, and creates a GitHub release tagged `v<version>`. Release
notes are generated from conventional commit messages. macOS packages are not produced by this workflow, but macOS can
be built from source with the publish command above. Portable builds skip update checks.

## Tests and CI

The solution includes a `Tests/Tests.csproj` NUnit project (with `coverlet.collector` and the NUnit test adapter). It
currently contains a placeholder test. `ci.yml` runs on pushes and pull requests to `master` and on manual dispatch: it
restores and builds the solution, then runs the test project. The release workflow runs the same test step before
publishing.

## Contributing

- Follow the rules in `.editorconfig`.
- Add a note to [CHANGELOG.md](../CHANGELOG.md) for user-visible changes.
- Update the relevant page in [docs](README.md) when behavior changes.
- Keep [known limitations](Troubleshooting.md#known-limitations) accurate; remove entries only when the issue is fixed.
- The project is licensed under GPL-3.0; see [LICENSE](../LICENSE).
