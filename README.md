# Rclone Mount Manager

A lightweight Windows GUI for mounting cloud storage and remote servers
as local drives, built on top of **rclone** and **WinFsp**.

## Why this project exists

The goal was to have a lightweight tool for mounting network drives on
Windows, and one that would be free. For this reason the project relies
on two established, free tools instead of reinventing them:

- **[rclone](https://rclone.org)** (MIT license) — handles the connection
  and synchronization with cloud services and network protocols.
- **[WinFsp](https://winfsp.dev)** (GPLv3/FLOSS license) — lets those
  drives be mounted directly in Windows Explorer.

These two components are **not bundled** with the program: it detects
them automatically on startup and, if missing, downloads and installs
them itself (showing a window first that explains what will be
downloaded and under which licenses, and leaving it to the user to
accept WinFsp's license during its own guided installer).

## What it does

- Mounts cloud storage and remote servers through rclone:
  Google Drive, Microsoft OneDrive, Dropbox, WebDAV (Nextcloud/ownCloud),
  SFTP, FTP/FTPS, S3 and S3-compatible storage.
- Lets you choose between mounting as a **drive letter** (which can also
  show up as a network drive in File Explorer) or as an **NTFS folder**.
- Lets you configure rclone's VFS parameters (cache mode, buffer size,
  etc.) through ready-made or fully customizable presets.
- Exports/imports the entire configuration (configured mounts + the
  dedicated rclone configuration file) as a password-protected backup.
- Is available in multiple languages (Italian, English, French, Spanish,
  Portuguese, Russian, Arabic, Chinese).

## Requirements

- Windows with .NET Framework 4.5 or later.
- No additional libraries to install to build or run the program itself:
  rclone and WinFsp are handled automatically as described above.

## First run

On the very first launch (and never again afterwards, unless
`settings.json` is deleted), the program shows a brief disclaimer and
then lets you pick a language from whichever `lang-<code>.json` files
are present — both screens are always in English, since no language has
been chosen yet. From then on the chosen language applies everywhere,
including the dependency check and any existing configuration it finds.

## Testing status

So far this has only been tested on **Windows 11**. It should also run
on earlier versions of Windows that include .NET Framework 4.5 or later
(such as Windows 10, where it comes preinstalled). On Windows 7 — which
only ships with .NET Framework 3.5 by default — .NET Framework 4.5+
needs to be installed separately first; it hasn't been tested there yet.

The **S3 / S3-compatible storage** backend has not been tested against a
real S3 server — the option is implemented following rclone's own
configuration for it, but hasn't been verified in practice.

Bug reports, especially about environments other than Windows 11, are
welcome.

## Download

Pre-built releases are available as a zip archive (executable, language
files, `LICENSE.txt`, `presets.json`, `startupDownloadLinks.json`) — see
the [Releases](../../releases) section of this repository.

## Building from source

See `README.txt` for detailed instructions: in short, just run
`build.bat`, which finds the C# compiler already included in Windows
(`csc.exe`) on its own and produces the executable.

## Releasing (for maintainers)

This repository includes a GitHub Actions workflow
(`.github/workflows/build.yml`) that builds the official release on a
real Windows runner, targeting .NET Framework 4.7.2 (GitHub's Windows
runners no longer ship the targeting pack for 4.5, the program's actual
minimum requirement — the compiled executable still only calls APIs
available since 4.5, this only affects which reference assemblies the
compiler checks against). To publish
a new release:

1. Push a tag that starts with `v` (e.g. `v1.0.0`):
   ```
   git tag v1.0.0
   git push origin v1.0.0
   ```
2. GitHub Actions builds the project and automatically creates a
   Release with `rclone-mount-manager-release.zip` attached (executable,
   language files, `LICENSE.txt`, `presets.json`,
   `startupDownloadLinks.json`).

You can also trigger a build manually, without publishing a release,
from the Actions tab (`Build and Release` > `Run workflow`) — useful to
verify the build works before tagging.

### Code signing (optional)

The workflow can optionally sign the executable through
[SignPath Foundation](https://signpath.org), which provides free code
signing for qualifying open-source projects — this avoids "unknown
publisher" warnings and antivirus false positives on unsigned binaries.
Signing is entirely optional and inactive until configured: see the
comments in `.github/workflows/build.yml` for the exact secrets/variables
to set once your project is approved.

## License

This project is distributed under the **GNU General Public License
v3.0** — see [`LICENSE.txt`](LICENSE.txt) for the full text.

Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it

## Notes

The developer is Italian, so some comments in the source code are
written in Italian.

This project's code was developed with the assistance of Claude
(Anthropic).
