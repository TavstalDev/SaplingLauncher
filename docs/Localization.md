# Localization

Interface strings are read from YAML translation files at runtime rather than hard-coded in the views.

## File format

The default translation is embedded in the application as `Assets/Lang/en.yml`. Additional files are loaded from
`<translations directory>/<language>.yml`, where the directory is configurable in
[Settings](Settings.md#launcher-tab).

The loader flattens nested YAML mappings into dotted keys. For example:

```yaml
settings:
  autoUpdate: Automatic updates
  updateInterval: Update interval
```

produces the keys `settings.autoUpdate` and `settings.updateInterval`. YAML sequences are flattened as `key[0]`,
`key[1]`, and so on. Missing keys are logged and the raw key is displayed, which makes untranslated strings easy to spot.

The `Translate(key, args)` helper passes arguments through `string.Format`, and the XAML `{localization:Translate ...}`
markup extension creates a binding so labels refresh when the language changes.

## Adding a language

1. Copy `Desktop/Assets/Lang/en.yml` to a new file named after the language code (for example `de.yml`).
2. Translate the values, keeping all keys and placeholders intact.
3. Place the file in the configured translations directory (or in `Desktop/Assets/Lang/` for an embedded default).
4. Add the language code to the available-languages list in the application if it should appear in the settings dropdown.

## Current status

Only English (`en`) is bundled and offered in the settings dropdown at present. The translation service can load local
files or fetch them from the project repository. Language switching is an area open for contribution.
