# Mods, resource packs, and shader packs

Sapling Launcher can search Modrinth and install three kinds of content into an instance:

- **Mod** (`.jar`)
- **Resource pack** (`.zip`)
- **Shader pack** (`.zip`)

Open an instance's Mods, Resource Packs, or Shader Packs page and choose the download action to open the resource
browser.

## Searching and installing

The resource browser searches the locally cached Modrinth metadata. Results are filtered by:

- mod loader (`forge`, `fabric`, `neoforge`, `quilt`) for mods, and
- the instance's Minecraft version.

Projects already installed in the instance are detected by their Modrinth project ID. Selecting a resource opens a
review dialog that lists the files to download and any dependencies that will be installed alongside them. After
confirmation, files are downloaded in parallel, verified, and written to the instance:

| Resource | Destination |
|---|---|
| Mod | `<instance>/mods/` |
| Resource pack | `<instance>/resourcepacks/` |
| Shader pack | `<instance>/shaderpacks/` |

Installed resources are recorded in `<instance>/resources.json` with their project/version IDs, file names, and hashes.
The cache of project metadata and images lives under the configured `cache/` directory; see
[Troubleshooting](Troubleshooting.md#data-directory-reference).

## Enabling and disabling content

Resources can be toggled without deleting them. The launcher renames files:

- `.jar` → `.jar.dis` and back for mods,
- `.zip` → `.zip.dis` and back for resource packs and shader packs.

Removing a resource deletes both the file and its entry in `resources.json`. Each resource page also has an action to
open the corresponding folder in your file manager.

## Modpacks

Modpacks use the same resource model. Creating an instance from a Modrinth modpack downloads the `.mrpack`, imports its
files and overrides, and populates the instance's resource metadata. See
[Instances](Instances.md#modpack) for the modpack creation flow.
