# Recon Media Player

A media player with **custom skins** (`.reconskin`), wide format support and physical **Audio CD and DVD playback**, built in C# on .NET and Avalonia.

Recon Media Player is a **Recon-branded extra app** by the Recon Towers Dev Department. It stands on its own and is not part of the writing and publishing workflow of the RT apps (Reader, Story Tracker, Press, Author Desk and Audio Studio).

[![Status](https://img.shields.io/badge/status-early%20skeleton-9b1c31?style=for-the-badge&labelColor=150e22)](ROADMAP.md)
[![Platforms](https://img.shields.io/badge/platforms-Windows%20%7C%20macOS%20%7C%20Linux-1f6feb?style=for-the-badge&labelColor=150e22)](ROADMAP.md)
[![Licence](https://img.shields.io/badge/licence-proprietary-f2b417?style=for-the-badge&labelColor=150e22)](LICENSE)

> **Status: an early skeleton.** The project structure, the plugin contracts and a first app shell exist. It can't play media yet and there is no release. Nothing here is a promise of a date. See the [roadmap](ROADMAP.md).

## Documentation

- [Roadmap](ROADMAP.md) · [Changelog](CHANGELOG.md)
- [Design note](docs/design-note.md) · [Decisions waiting for the owner](docs/decisions.md)
- [Full architecture and specification](MEDIA_PLAYER_SPECIFICATION.md)
- [Contributing](CONTRIBUTING.md) · [Security](SECURITY.md) · [Getting help](SUPPORT.md) · [Licence](LICENSE)

## Trying the skeleton

You need the .NET 8 SDK. From the repository folder, run `run-player.bat` on Windows, or:

```
dotnet run --project src/ReconMediaPlayer.App/ReconMediaPlayer.App.csproj
```

## What it is meant to do

The goals below come from the specification. None of them is finished yet.

- **Language & Runtime:** C# (.NET 8/9)
- **UI Framework:** Avalonia UI (GPU-accelerated, transparent shaped windows, XAML)
- **Universal Media & Legacy Support:**
  - Modern Audio/Video: MP4, MKV, WebM, MP3, FLAC, WAV, AAC
  - Full Ogg Suite: Ogg Vorbis (`.ogg`), Opus (`.opus`), Ogg FLAC (`.oga`), Speex (`.spx`)
  - Audiophile & Archival: DSD (`.dsf`, `.dff`), Monkey's Audio (`.ape`), WavPack (`.wv`), Musepack (`.mpc`), ATRAC
  - DivX Ecosystem: DivX 3/4/5/6 (`.divx`), DivX Ultra with menus/XSUB, Xvid, MS-MPEG4
  - Legacy Video: Flash (`.flv`, `.f4v`, interactive `.swf` via Ruffle), Transport Streams (`.ts`, `.mts`, `.m2ts`), RealMedia (`.rm`, `.rmvb`), QuickTime Sorenson, Bink Video (`.bik`, `.bk2`), Windows Media Center (`.dvr-ms`, `.wtv`)
  - Chiptunes & Tracker Modules: Amiga MOD, XM, S3M, IT, C64 SID, NES NSF, SNES SPC, and SoundFont-driven MIDI
- **Disc Support:** Physical Audio CDs (CDDA + MusicBrainz TOC tags), DVD-Video (interactive menus, chapter navigation, audio/subtitle tracks), VCD, and Blu-ray
- **Archiving & Ripping Suite:**
  - 1:1 bit-for-bit ISO backups for DVDs & data discs
  - Lossless Audio CD ripping to FLAC/ALAC/WAV with AccurateRip verification and metadata tagging
  - Lossless MKV DVD title remuxing (zero quality loss)
  - Scratched disc recovery mode (spindle speed throttling, adaptive retries, bi-directional sector reading)
- **Skinning Engine:** Custom `.reconskin` ZIP bundles with dynamic layout, alpha shape masking, sprite slices, and themes
- **Plugin System:** Extensible audio DSP, visualizers, decoders, and metadata scrapers
