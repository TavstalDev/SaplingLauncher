# Launcher features

## Automatic updates

Updates are provided by [Velopack](https://velopack.io/) from the
[Sapling Launcher GitHub repository](https://github.com/TavstalDev/SaplingLauncher).

At startup, the launcher checks for an update when:

- automatic updates are enabled in [Settings](Settings.md#launcher-tab), and
- the configured next-check time has passed (the interval defaults to 24 hours).

When an update is found, the launcher downloads it and restarts to apply it. A portable-status check (`IsPortable()`)
determines this: portable and source builds are reported as "not installed" and skip update checks entirely. The same
check decides where launcher data is stored; see [Data location](Installation.md#data-location). Release packages are
built by the release workflow; see [Development](Development.md#release-packaging).

## Patch notes

The Patch page renders the latest GitHub releases as Markdown cards with a "Read More" link to the release. Releases are
cached in `<cache>/github_cache.json` and refreshed when the cache refresh date passes (once per day by default). If
GitHub cannot be reached, an empty list is cached and the page shows an empty-state message.

## Discord Rich Presence

The launcher reports its current activity to Discord using application ID `1178002101561995416`:

| Situation | Status |
|---|---|
| Startup | Starting... |
| Main window | Browsing instances... |
| Create-instance window | Creating instance... |
| Edit-instance window | Editing instance... |

Presence is cleared when the main window closes. There is no setting to disable this integration yet.

## About page

The About page shows the launcher version, source branch, build date, and the GPL-3.0 license text embedded in the
application.

## Single instance

A global mutex prevents two copies of the launcher from running at the same time. A second launch exits immediately
without showing a message.
