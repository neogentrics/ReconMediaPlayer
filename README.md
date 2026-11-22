# Recon Media Player

A custom, next-generation media player built in **C# (.NET)** featuring full **custom skinning (`.reconskin`)**, comprehensive media and streaming codec support, and physical **DVD-Video & Audio CD playback**.

Part of the **Recon Apps Dev Unit**.

---

## Documentation

- **Full Architecture & Specification:** [MEDIA_PLAYER_SPECIFICATION.md](file:///mnt/e/Github%20Projects/ReconMediaPlayer/MEDIA_PLAYER_SPECIFICATION.md)

## Core Capabilities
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
