# Third-party notices

Recon Media Player uses open-source parts, each under its own licence. This page lists them. It is kept up to date at every release, and each licence is read from the package itself when the part is added (see [CONTRIBUTING.md](CONTRIBUTING.md)).

**Status: a starting list.** Nothing has been released yet. These are the packages the app uses today. Each licence was read from the package itself.

| Part | What it is used for | Licence |
|---|---|---|
| [Avalonia](https://avaloniaui.net/) (and its desktop, Fluent theme and font packages) | The windows and controls | MIT |
| [Inter](https://rsms.me/inter/) (through Avalonia's font package) | The default font | SIL Open Font Licence 1.1 |
| [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet) | How the app's code is organised | MIT |
| [LibVLCSharp](https://github.com/videolan/libvlcsharp) | The .NET wrapper for the player engine | LGPL 2.1 or later |
| [LibVLC](https://www.videolan.org/vlc/libvlc.html) 3.0.24, a trimmed set from `VideoLAN.LibVLC.Windows` (Windows) | Playing sound and video | LGPL 2.1 or later; the libraries inside it are listed in [the player engine](docs/player-engine.md) |
| [TagLibSharp](https://github.com/mono/taglib-sharp) | Titles, artists, albums and covers | LGPL 2.1 |
| [SkiaSharp](https://github.com/mono/SkiaSharp) and the [Skia](https://skia.org/) engine inside it | Drawing | MIT (wrapper), BSD 3-Clause (Skia) |
| [HarfBuzzSharp](https://github.com/mono/SkiaSharp) and [HarfBuzz](https://harfbuzz.github.io/) | Laying out text | MIT |
| [ANGLE](https://chromium.googlesource.com/angle/angle) (Windows only) | Graphics on Windows | BSD 3-Clause |
| [MicroCom](https://github.com/kekekeks/MicroCom), [Tmds.DBus.Protocol](https://github.com/tmds/Tmds.DBus) | Talking to the system | MIT |

## Parts planned, not yet in the code

| Part | For | Licence, as the project states it |
|---|---|---|
| libbluray (in the engine, left out until needed) | Unprotected Blu-ray discs | LGPL 2.1 |
| libopenmpt | Tracker music | BSD |
| Game_Music_Emu and FluidSynth | Game music and MIDI | LGPL 2.1 |
| Microsoft.Data.Sqlite | The library database | MIT |
| Velopack | Installers and updates | MIT |

## Credits the engine's libraries ask for

Portions of this software are copyright The FreeType Project. This software is based in part on the work of the Independent JPEG Group.

## LGPL parts

An LGPL part is shipped as its own separate file that you can replace, never merged into the app's own program, and its licence text goes with every release. The engine is in the `libvlc` folder beside the app the wrapper is `LibVLCSharp.dll` and the tag reader is `TagLibSharp.dll`.

**Still to do before any release:** put the LGPL licence texts in the installer.
