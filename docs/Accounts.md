# Accounts and skins

An account must be selected before you can launch an instance. Open the Accounts window from the main window to add,
select, refresh, or remove accounts.

## Microsoft accounts

The Microsoft sign-in flow offers two methods:

- **Device code**: the launcher shows a code and a QR code. Open the verification URL, enter the code, and the launcher
  completes sign-in through either a browser listener or a device-code polling listener.
- **Browser redirect**: the launcher opens an authentication URL and listens for the redirect.

On success, the launcher checks for duplicate account UUIDs, saves the account, selects it if no account was selected
yet, and fetches the account's skins and capes into the cache.

Existing Microsoft accounts are validated on startup: expired tokens are refreshed, and profiles are re-fetched. You can
also refresh an account manually. Refresh is skipped if the account is busy, the token is not expired, or there is no
refresh token.

## Offline accounts

Offline accounts use a username of up to 16 characters (letters, digits, and underscores). The launcher derives an
offline UUID from the name and stores empty access/refresh tokens. Duplicate UUIDs are rejected. When possible, the
launcher fetches a matching skin from Mojang by name.

## Selecting and removing accounts

Selecting an account updates the globally selected account. Removing the selected account automatically selects the
first remaining account, or clears the selection when none remain.

## Token storage

Access and refresh tokens are encrypted rather than stored as plain text. On first run, the launcher generates random
key material and writes it to `<appDir>/.keys` in a GUID-named file containing JSON. `<appDir>` is the OS-specific
application directory:

- Windows: `%LOCALAPPDATA%\.saplingLauncher`
- Linux: `~/.local/share/.saplingLauncher`
- macOS: `~/Library/Application Support/saplingLauncher`

The file holds the Windows entropy value and the Linux/macOS keys used by the data protector. The launcher uses a fixed
application name (`SaplingLauncher`) and protector purpose (`SaplingLauncher.Encryption.v1`). Keep the `.keys` directory
if you want saved accounts to keep working: regenerating the keys prevents previously encrypted tokens from being
decrypted. The key location is the same for portable and installed builds. See also
[Data location](Installation.md#data-location).

## Skins and capes

- Upload a skin by selecting a PNG file. The launcher stores the texture, preview, and head images under
  `cache/skins/<account id>/` and detects the classic or slim model from the texture dimensions.
- Selecting a skin uploads it to Mojang using the configured account and refreshes the profile.
- Capes come from the Mojang profile and are cached as `cache/capes/<cape id>.png`. A "None" option hides the active cape.

Changing the skin model does not currently refresh the 2D preview image; see
[known limitations](Troubleshooting.md#known-limitations). A 3D skin preview is on the project TODO list.
