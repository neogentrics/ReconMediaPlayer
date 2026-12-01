# Third-party notices

Recon Media Player uses open-source parts, each under its own licence. This page lists them. It is kept up to date at every release, and each licence is read from the package itself when the part is added (see [CONTRIBUTING.md](CONTRIBUTING.md)).

**Status: a starting list.** Nothing has been released yet. These are the packages the skeleton references today. The licences below are what each project states, and step zero of the [roadmap](ROADMAP.md) confirms each one from the real package before anything ships.

| Part | What it is used for | Licence |
|---|---|---|
| [Avalonia](https://avaloniaui.net/) (and its Fluent theme package) | The windows and controls | MIT |
| [Inter](https://rsms.me/inter/) (through Avalonia's font package) | The default font | SIL Open Font Licence 1.1 |
| [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet) | How the app's code is organised | MIT |
| [LibVLCSharp](https://github.com/videolan/libvlcsharp) | The .NET wrapper for the player engine | LGPL 2.1 |
| [NAudio.Core](https://github.com/naudio/NAudio) | Sound-processing maths | MIT |
| [TagLibSharp](https://github.com/mono/taglib-sharp) | Reading file tags | LGPL 2.1 |

## Parts planned, not yet in the code

| Part | For | Licence, as the project states it |
|---|---|---|
| LibVLC, the native engine | Playing almost everything | LGPL 2.1 or later. The exact package, and whether any part of it is GPL, is checked in step zero |
| libbluray | Unprotected Blu-ray discs | LGPL 2.1, checked in step zero |
| libopenmpt | Tracker music | BSD |
| Game_Music_Emu and FluidSynth | Game music and MIDI | LGPL 2.1 |
| Microsoft.Data.Sqlite | The library database | MIT |
| Velopack | Installers and updates | MIT |

## LGPL parts

An LGPL part is shipped as its own separate file that you can replace, never merged into the app's own program, and its licence text goes with every release.
