<div align="center">

<a href="ROADMAP.md"><img src="docs/brand/banner.png" width="100%" alt="Recon Media Player by the Recon Towers Dev Department. Music, video and discs, your way."></a>

<br>

[![Build](https://img.shields.io/github/actions/workflow/status/neogentrics/ReconMediaPlayer/build.yml?branch=main&style=for-the-badge&label=build&labelColor=150e22)](https://github.com/neogentrics/ReconMediaPlayer/actions/workflows/build.yml)
[![Status](https://img.shields.io/badge/status-in%20planning-9b1c31?style=for-the-badge&labelColor=150e22)](ROADMAP.md)
[![Platforms](https://img.shields.io/badge/windows%20%7C%20macOS%20%7C%20linux-b79cff?style=for-the-badge&labelColor=150e22)](ROADMAP.md)
[![Price](https://img.shields.io/badge/price-free-f2b417?style=for-the-badge&labelColor=150e22)](LICENSE)

**[What it will do](#what-it-will-do)** &nbsp;·&nbsp; **[What's next](#whats-next)** &nbsp;·&nbsp; **[Roadmap](ROADMAP.md)** &nbsp;·&nbsp; **[What's new](CHANGELOG.md)** &nbsp;·&nbsp; **[Get help](SUPPORT.md)**

</div>

<br>

Play your music, videos, audiobooks and discs on your own computer, in a window that can look like anything. You won't need
an account, and nothing is sent anywhere unless you ask.

Recon Media Player is a **Recon**-branded extra app from the Recon Towers Dev Department. It stands on its own. It isn't part
of the writing and publishing apps (RT Markdown Reader, RT Story Tracker, RT Author Desk, RT Press and RT Audio Studio), but
it is a good place to *listen* to what they make, such as an audiobook from RT Audio Studio.

> **Status: in planning.** There is nothing to download yet. The first alpha is being built: it plays files, and the rest of the
> [plan](ROADMAP.md) is still to come. Nothing here is a promise of a date.

### What it will do

These are the plans, in the order they are planned. None of them is built yet.

- **Play it.** Music and video, a queue, subtitles, the covers and names from your files. Hardware video decoding, and a
  published list of the formats that were tried.
- **Your library and playlists.** The folders you choose, searchable, with M3U, PLS, XSPF and WPL playlists.
- **Audiobooks.** Pick up where you stopped, jump by chapter, bookmarks, a sleep timer.
- **Audio CDs and, later, DVDs and Blu-ray you made yourself.** Shop-bought copy-protected discs are not planned.
- **Skins.** Custom windows in any shape, as `.reconskin` files that are pictures and a layout, never code.
- **Sound and sights.** A ten-band equaliser, gapless playback, even volume and visualisers.
- **Copying your own Audio CDs** to FLAC, WAV or ALAC.

On Windows, Mac and Linux, with the shared Recon Towers themes and looks.

### What's next

The first step is **step zero**: five small tests of the hard parts, such as video inside an odd-shaped window and exactly
which parts the player engine includes. Then comes a first alpha, a plain player for Windows, and **1.0.0** on all three
systems. It starts when the owner says so. Everything is in the [roadmap](ROADMAP.md).

| | |
|---|---|
| [Roadmap](ROADMAP.md) | Every release, what is in it, and what is left for later |
| [Design note](docs/design-note.md) | The main technical choices, with the options and the reasons |
| [Decisions](docs/decisions.md) | The questions the plan needed answered, and the owner's answers |
| [Specification](MEDIA_PLAYER_SPECIFICATION.md) | The original idea, from before the plan |

## Trying the skeleton

For people working on the code. You need the .NET 10 SDK. From the repository folder, run `run-player.bat` on Windows, or:

```
dotnet run --project src/ReconMediaPlayer.App/ReconMediaPlayer.App.csproj
```

It plays sound and video files. On Linux you need VLC's libraries installed (`libvlc-dev` and `vlc-plugin-base` on Ubuntu); on Windows the engine comes with the build.

## Help, security and licence

- Something wrong, or an idea: use an [issue form](https://github.com/neogentrics/ReconMediaPlayer/issues/new/choose). The forms have places for screenshots.
- A security problem goes privately, as [SECURITY.md](SECURITY.md) says. A media player opens files from many places, so a file that crashes it counts.
- [Contributing](CONTRIBUTING.md): the source is public, but code contributions are by invitation only.
- [Third-party notices](THIRD_PARTY_NOTICES.md): the open-source parts used, and their licences.
- Free to use, and proprietary: see the [licence](LICENSE).
