---
title: Recon Media Player Roadmap
subtitle: A skinnable media player for the desktop
author: Recon Towers Dev Department
date: 2026-11-30
tags: [roadmap, planning]
---

# Roadmap

Recon Media Player is a Recon-branded extra app. It has no job in the RT apps' writing and publishing workflow, and it isn't scheduled: the owner starts building it when he chooses. This page lists the phases from the [specification](MEDIA_PLAYER_SPECIFICATION.md), each one something that can be tested on its own. The dates in the specification's chart are a plan, not a promise.

**Legend:** Size: **S** ≈ a day, **M** ≈ a few days, **L** ≈ a week or more

| Phase | Theme | Status |
|---|---|---|
| 0 | The skeleton: solution, app shell, plugin contracts | ✅ Done, never released (0.1.0-alpha) |
| 1 | Core engine: audio and video playback, then optical discs | 📋 Not started |
| 2 | The window and skins: transparent shell, `.reconskin` loader, a classic and a modern skin | 📋 Not started |
| 3 | Sound and sights: equaliser and FFT, visualiser canvas | 📋 Not started |
| 4 | Library and polish: SQLite library, playlists, CD-Text and MusicBrainz tags | 📋 Not started |
| Later | Disc archiving and ripping, plugins from outside, legacy formats | ❓ Needs decisions |

## Phase 1: Core engine

- **Playback (L).** Audio and video through LibVLC, with hardware decoding.
- **Discs (L).** Audio CDs, then DVD-Video with menus and chapters.

## Phase 2: The window and skins

- **The shell (M).** Skinned, irregular windows on Avalonia.
- **Skins (L).** The `.reconskin` format, the loader and live switching, plus two skins to start.

## Phase 3: Sound and sights

- **Equaliser and meters (M).** NAudio for the signal work.
- **Visualisers (M).** A canvas that plugins can draw on.

## Phase 4: Library and polish

- **The library (M).** Tracks and playlists in SQLite, with the common playlist formats in and out.
- **Tags (S).** Track names for Audio CDs from CD-Text and MusicBrainz.

## Before any release

- Every library must have a licence we can ship under, and a notices file lists them.
- Disc features need a legal check in each country they ship to: some playback and copy-protection rules vary.
- Installers and self-update for Windows, Mac and Linux, tested on all three, like the other apps.
