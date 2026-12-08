# Changelog

All notable changes to Recon Media Player are documented here.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [Unreleased]

### Added
- A Windows installer, and updates inside the app: it finds and downloads new versions, shows one notice with Restart to update and Later, and installs when asked or when closed. Settings and the queue are kept. Checking can be turned off in Help.
- Open With: on Windows it can add itself to the "Open with" list for sound, video and playlist types, without becoming the default for any of them.
- Themes: the 26 shared Recon themes, with Auto following the system, and the Solid, Metallic and Glass looks.
- The keyboard runs it: Space plays and pauses, the arrows seek and change the volume, F is full screen, M mutes, and Ctrl+K finds any command by name and shows its keys.
- It remembers where you were: reopen it and the queue, the file and the second are back, waiting for Play. The window size, volume, shuffle, repeat and subtitle look come back too.
- Now playing: the title, artist, album and cover from the file's tags, or the file name when it has none.
- Subtitles and tracks: choose the sound and subtitle track. Subtitle files next to a video (`.srt`, `.vtt`, `.ass`) load by themselves, others can be loaded or dropped on the window, and plain subtitles can be made larger or coloured.
- A play queue: add files, folders and playlists, remove, move up and down, shuffle, repeat one or all, and save it as an M3U or M3U8 playlist. Saving a playlist you opened keeps it as it was. A file that can't play is skipped with a message. A playlist can't make the app reach out to the web, and one that names files on another computer asks before opening them.
- It plays. Open a file or a folder, or drop one on the window: play, pause, stop, seek, volume, mute, speed from half to double, and full screen with the controls over the picture. The formats tried are listed in `docs/formats.md`.
- An icon (a disc with a play mark), a banner, and the README laid out like the other Recon Towers apps, with a starting `THIRD_PARTY_NOTICES.md`. The scripts that draw the icon and banner are in `scripts/`.
- The roadmap is rewritten as small releases, with a design note on the main technical choices and a list of questions for the owner (`docs/design-note.md`, `docs/decisions.md`).
- The repository's plan and policy files: roadmap, licence, contributing, code of conduct, security, support, issue and pull request templates, and a code owner.

### Changed
- The project builds on .NET 10 and has automated tests, which make their own tiny test sounds and pictures.
- The unused starting code (plug-in contracts, skin loader, equaliser, disc and ripping stubs) is removed until the release that needs it.
- The README says plainly where the project stands: an early skeleton, not yet usable.

## [0.1.0-alpha]

### Added
- The first skeleton: the solution, the app shell, the plugin contracts, and starting points for the core engine, the library and the skin loader. It was never released.
