# Recon Media Player — Architectural Blueprint & Specification

> **Project Name:** Recon Media Player (Recon Apps Dev Unit)  
> **Target Framework:** C# / .NET 8 or 9  
> **UI Layer:** Avalonia UI (Cross-Platform XAML, GPU Accelerated, Dynamic Styling)  
> **Media Backend:** LibVLCSharp (.NET Core LibVLC wrapper) + NAudio (DSP & FFT)  
> **Created Date:** November 2026  

---

## 1. Executive Summary & Vision

Recon Media Player is an independent, next-generation media player designed to blend the best aspects of classic **Windows Media Player** (rich skinning, library management, visualizations, and disc playback) with the robust format compatibility of **VLC**, built entirely from scratch in **C# (.NET)**.

Unlike modern stripped-down players, Recon Media Player focuses on:
1. **Total Custom Skinning:** Irregular window geometries, custom bitmap/vector skins, transparency masks, and user-swappable themes (`.reconskin`).
2. **Comprehensive Media & Physical Disc Support:** Full native playback of modern audio/video formats alongside **Audio CDs** and **DVD-Video discs** (including interactive DVD menus and chapter navigation).
3. **Modular C# Extensibility:** A clean plugin architecture allowing custom visualizers, audio DSPs (equalizers, normalizers), metadata fetchers, and decoders.

---

## 2. Core Functional Requirements

### 2.1 Media Format & Stream Compatibility

| Category | Formats & Protocols Supported | Implementation Strategy |
| :--- | :--- | :--- |
| **Modern & Hi-Res Audio** | `.mp3`, `.flac`, `.wav`, `.aac`, `.m4a`, `.alac`, `.aiff`, `.wma`, `.opus` | LibVLCSharp / NAudio |
| **Ogg Ecosystem & Audiophile** | `.ogg`, `.oga`, `.spx` (Speex), `.opus`, `.ape` (Monkey's Audio), `.wv` (WavPack), `.tta`, `.tak`, `.shn`, `.dsf`, `.dff` (DSD/SACD), `.mpc` (Musepack) | LibVLC / NAudio native decoders |
| **Retro Tracker & Chiptunes** | `.mod`, `.xm`, `.s3m`, `.it`, `.sid` (C64), `.nsf` (NES), `.spc` (SNES), `.vgm`, `.gym`, `.mid`, `.midi`, `.kar` | LibOpenMPT / Sidplay / SoundFont synthesis (FluidSynth) |
| **Modern Video & Streams** | `.mp4`, `.mkv`, `.avi`, `.webm`, `.mov`, `.wmv`, `.m4v`, `.ts`, `.mts`, `.m2ts`, `.3gp`, `.ogv` | LibVLCSharp (DXVA2/D3D11VA/VAAPI hardware acceleration) |
| **DivX & Classic AVI Codecs** | `.divx`, `.avi` (DivX 3/4/5/6, DivX Ultra with XSUB & menus, Xvid, MS-MPEG4, 3ivx) | LibVLC / FFmpeg MPEG-4 Part 2 demuxers |
| **Legacy Video Ecosystems** | `.flv`, `.f4v`, `.swf` (Flash), `.rm`, `.rmvb`, `.ra` (RealMedia), `.bik`, `.bk2`, `.smk` (Bink/Smacker game video), `.dvr-ms`, `.wtv` (Windows Media Center), `.mov` (Sorenson/Cinepak) | LibVLC / FFmpeg + Ruffle interactive engine |
| **Physical Optical Discs** | **Audio CD (CDDA)**, **DVD-Video (ISO, VIDEO_TS, Disc)**, **VCD / SVCD**, **Blu-ray** | `DriveInfo` disc detection + LibVLC `cdda://`, `dvdnav://`, `dvd://` |
| **Playlists** | `.m3u`, `.m3u8`, `.pls`, `.wpl` (Windows Media Player), `.xspf`, `.zpl`, `.cue` | Custom C# XML/Text parser and exporter |
| **Subtitles** | `.srt`, `.vtt`, `.ass`, `.ssa`, `.sub`, `.idx`, `.xsub` (DivX), embedded MKV/MP4 tracks | LibVLC subtitle engine with custom font/styling |
| **Network Streams** | HTTP/HTTPS audio/video, HLS (`.m3u8`), DASH (`.mpd`), RTSP, Icecast / Shoutcast | LibVLC streaming pipeline |

---

### 2.2 Comprehensive Legacy Video & DivX Engine

To guarantee that any video from the late 1990s through today plays flawlessly:

1. **DivX & MPEG-4 Part 2 Suite:**
   - **DivX 3.11 Alpha to DivX 6 (`.divx`, `.avi`):** Full backwards compatibility with early internet video encodes.
   - **DivX Ultra Features:** Native support for DivX Ultra media containers including interactive disc-like menus, chapter markers, multi-audio selection, and embedded **XSUB** subtitle streams.
   - **Xvid & Open DivX Clones:** Full support for Xvid, 3ivx, and MS-MPEG4 v1/v2/v3.
2. **Microsoft Windows Legacy Formats:**
   - **Windows Media Video (`.wmv`, `.asf`):** WMV7, WMV8, WMV9, and VC-1 with WMA 9.2 / WMA Lossless / WMA Pro audio.
   - **Windows Media Center Recordings (`.dvr-ms`, `.wtv`):** TV broadcast captures with embedded guide and closed-caption metadata.
   - **Microsoft Video 1 (MSVC) & Cinepak:** Ancient 1990s AVI compression formats.
3. **RealNetworks RealMedia (`.rm`, `.rmvb`, `.ra`, `.ram`):**
   - RealVideo 8/9/10 (RV30, RV40) variable bitrate streams and RealAudio (Cooker, ATRAC3).
4. **Apple QuickTime Classic:**
   - Sorenson Video 1/2/3 (SVQ1, SVQ3), Apple Animation (QuickTime RLE), Apple Graphics (SMC).
5. **Video Game Video Formats:**
   - RAD Game Tools **Bink Video (`.bik`, `.bk2`)** and **Smacker (`.smk`)** used in thousands of classic PC and console games.
6. **Flash & Transport Streams:**
   - **Flash Video (`.flv`, `.f4v`):** Sorenson Spark (H.263), On2 VP6, and H.264/AAC.
   - **Interactive Flash (`.swf`):** Audio/video track demuxing + open-source **Ruffle** engine bridge for interactive vector menus.
   - **Transport Streams (`.ts`, `.mts`, `.m2ts`):** Multi-Program Transport Streams (MPTS), AVCHD camcorder footage, and Blu-ray stream chunks with PID switching.

---

### 2.3 Universal Audio Engine (OGG, Audiophile & Retro Chiptunes)

Audio playback is engineered to handle everything from modern lossy streams to esoteric audiophile and retro tracker files:

1. **The Complete Ogg Container Suite:**
   - **Ogg Vorbis (`.ogg`):** Complete Vorbis decoding with full VorbisComment tag editing and replay-gain normalization.
   - **Ogg Opus (`.opus`):** Next-gen ultra-low latency, high-fidelity codec.
   - **Ogg FLAC (`.oga`):** Lossless audio packaged inside an Ogg bitstream container.
   - **Ogg Speex (`.spx`):** Voice-optimized legacy compression.
2. **Lossless & Audiophile Master Formats:**
   - **DSD / SACD Direct Stream Digital (`.dsf`, `.dff`):** DSD64, DSD128, and DSD256 with selectable direct DSD playback or real-time PCM downsampling.
   - **Monkey's Audio (`.ape`):** Ultra-high compression lossless audio with APEv2 tag reading.
   - **WavPack (`.wv`):** Hybrid lossless/lossy compression with correction files (`.wvc`).
   - **True Audio (`.tta`), TAK (`.tak`), and Shorten (`.shn`):** Niche and archival lossless audio formats.
   - **Musepack (`.mpc`):** Audiophile subband codec known for transparent quality at medium bitrates.
   - **ATRAC / OpenMG (`.at3`, `.oma`):** Sony Walkman and MiniDisc audio archives.
3. **Retro Tracker & Chiptune Music (Computer / Video Game Audio):**
   - **Module Trackers (`.mod`, `.xm`, `.s3m`, `.it`):** Integrated **LibOpenMPT** decoder for Amiga ProTracker, FastTracker 2, and ScreamTracker modules with channel muting and tempo control.
   - **Commodore 64 SID (`.sid`):** Integrated cycle-accurate 6581/8580 SID emulation (via libsidplayfp).
   - **Classic Game Soundtracks (`.nsf`, `.spc`, `.vgm`, `.gym`):** Nintendo NES sound format, Super Nintendo SPC700 dumps, and Sega Genesis YM2612 FM synth logs.
4. **General MIDI & SoundFont Engine (`.mid`, `.midi`, `.kar`):**
   - Software synthesizer engine supporting custom **SoundFont 2 (`.sf2`)** and **SFZ** soundbanks, allowing users to swap Roland, Yamaha, or Sound Blaster AWE32 soundbanks for rich MIDI playback.

---

### 2.4 Universal Optical Disc Engine (CD, DVD, Blu-ray & Data Discs)

A core pillar of Recon Media Player is universal disc handling—both for direct playback and high-integrity digital archiving / ripping.

#### A. Supported Disc Types & Filesystems
- **Audio CD (CDDA / Red Book):** Standard commercial music CDs, CD-Text support.
- **Enhanced / Mixed-Mode CD (CD-Extra):** Discs with both audio tracks and data partitions.
- **DVD-Video & DVD-Audio:** Commercial CSS-encrypted discs, home video recordings, ISOs, and raw `VIDEO_TS` folders.
- **Video CD (VCD / SVCD):** MPEG-1 / MPEG-2 stream playback.
- **Blu-ray (BD-ROM / BDMV / BDAV):** Unencrypted and home Blu-ray discs, ISOs, and folder structures.
- **Data Discs:** ISO 9660, Joliet, Rock Ridge, UDF (1.02 through 2.60) containing loose media files.

#### B. Playback Capabilities
1. **Optical Drive Detection & Auto-Mount:**
   - Detects connected optical units via `System.IO.DriveInfo.GetDrives()` where `DriveType == DriveType.CDRom`.
   - Windows device notification listener (`WM_DEVICECHANGE`) to automatically trigger disc identification and prompt actions on insertion.
2. **Audio CD Playback:**
   - Digital audio extraction over `cdda://` with gapless playback.
   - Automatic metadata scraping via MusicBrainz / FreeDB disc TOC hash.
3. **DVD-Video Interactive Playback:**
   - Full DVD interactive menus (`dvdnav://`), chapter skipping, title jumps, and multi-angle camera switching.
   - Dual/multi-language audio track selection (Dolby Digital AC-3, DTS, LPCM, AAC).
   - Subtitle stream selection and forced subtitle rendering.

---

### 2.3 Disc Archiving, Ripping & Scratched-Disc Recovery Engine

Recon Media Player includes a built-in disc preservation suite designed to create exact backups before physical discs degrade or scratch:

```mermaid
flowchart TD
    Disc["Optical Drive (CD / DVD / BD)"] --> ID["Disc Identifier & TOC Parser"]
    ID --> Mode{"Operation"}
    
    Mode -->|"Audio CD"| CD_Rip["Secure Audio Ripper"]
    Mode -->|"DVD-Video"| DVD_Rip["DVD Backup Engine"]
    Mode -->|"Data Disc"| ISO_Rip["1:1 ISO Image Creator"]
    
    CD_Rip --> Meta["MusicBrainz / Discogs Metadata Fetcher"]
    Meta --> Enc["Lossless Encoder: FLAC / ALAC / WAV + .cue"]
    
    DVD_Rip --> D1["1:1 Bit-for-Bit ISO Backup (All Menus/Extras)"]
    DVD_Rip --> D2["Remux to MKV (Lossless Audio/Video Tracks)"]
    DVD_Rip --> D3["Transcode (H.264/HEVC via FFmpeg/NVENC)"]
    
    ISO_Rip --> Hash["SHA-256 / MD5 Checksum Verification"]
    
    subgraph Recovery["Scratched Disc Recovery Engine"]
        SR["Adaptive Read Retries (1-32 passes)"]
        BS["Bad Sector Zero-Filling / Skip"]
        REV["Reverse Direction Sector Reading"]
    end
    
    CD_Rip -.-> Recovery
    DVD_Rip -.-> Recovery
    ISO_Rip -.-> Recovery
```

#### 1. Audio CD Ripping & Metadata Archiving
- **Rip Targets:** Lossless (**FLAC**, **ALAC**, uncompressed **WAV**) or High-Quality Lossy (**MP3 VBR/CBR 320k**, **AAC**, **Opus**).
- **AccurateRip & Jitter Correction:** Compares sector checksums against the online AccurateRip database to ensure bit-perfect rips.
- **Cue Sheet Generation:** Generates `.cue` sheets capturing exact track pre-gaps and indices for 1:1 disc re-burning.
- **Rich Metadata & Tag Injection:**
  - Embeds Artist, Album Artist, Album Title, Track Title, Track Number/Total, Release Year, Genre, and ISRC codes.
  - Automatically fetches high-resolution front/back cover art and embeds it into file tags using `TagLibSharp`.
  - Saves an external `album_metadata.json` alongside ripped tracks for complete archival tracking.

#### 2. DVD-Video Archiving & Ripping
- **1:1 Bit-for-Bit ISO Image Backup:**
  - Copies raw disc sectors into a mountable `.iso` file preserving all original menus, director's commentary, subtitles, and bonus features.
- **Lossless MKV Remuxing (MakeMKV style):**
  - Extracts individual titles and episodes directly into `.mkv` containers without re-encoding (preserves original MPEG-2/H.264 video and AC-3/DTS audio streams with zero generation loss).
- **DVD Metadata Preservation:**
  - Generates companion `dvd_info.json` containing: Title names, duration, chapter timestamps, aspect ratio (4:3 / 16:9), audio streams (channel count, codec, language code), and subtitle tracks.

#### 3. Scratched & Damaged Disc Recovery System
Physical discs with scratches often cause standard operating system copy operations to freeze or fail. Recon Media Player incorporates low-level recovery mechanisms:
- **Configurable Sector Retries:** Customizable retry attempts (from 1 up to 64 reads) before declaring a sector damaged.
- **Adaptive Read Head Speed Throttling:** Lowers drive spindle speed (e.g. from 52x down to 4x) to reduce laser vibration and dramatically increase read success on warped or scratched media.
- **Bi-Directional Sector Reading:** If forward reading hits an unreadable sector block, the engine jumps forward and reads backwards to isolate the exact damaged bytes.
- **Graceful Error Concealment:** For video/audio streams, corrupt sectors are soft-padded (interpolated or zero-filled) so media remains playable in the player rather than aborting the backup.

---

## 3. Architecture & Tech Stack

```mermaid
flowchart TD
    subgraph UI["UI & Presentation Layer (Avalonia UI XAML)"]
        SW["Shaped Transparent Window (Custom Chromeless)"]
        SM["SkinManager (Dynamic Asset & Layout Loader)"]
        VM["PlayerViewModel / PlaylistViewModel (MVVM)"]
        VIS["Visualizer Canvas (OpenGL / SkiaSharp)"]
    end

    subgraph Core["Core Engine (C# / .NET 8+)"]
        Engine["PlaybackController (State Machine: Play/Pause/Stop/Seek)"]
        DiscEngine["OpticalDiscManager (CDDA & DVDNav Handler)"]
        AudioDSP["AudioDspPipeline (10-Band EQ, Preamp, Reverb)"]
        LibMgr["Library & Database (SQLite / LiteDB)"]
    end

    subgraph Hardware["Media Pipeline"]
        LibVLC["LibVLCSharp (.NET Core VLC Engine)"]
        NAudio["NAudio (Real-Time Audio Buffer & FFT Analysis)"]
        TagLib["TagLibSharp (ID3, Vorbis, MP4 Tags)"]
    end

    SW --> VM
    SM --> SW
    VM <--> Engine
    VIS <--> AudioDSP
    Engine <--> LibVLC
    Engine <--> DiscEngine
    Engine <--> AudioDSP
    AudioDSP <--> NAudio
    LibMgr <--> TagLib
```

### Why This Stack?
- **Avalonia UI:** Provides hardware-accelerated rendering across Windows and Linux, native XAML styling, and supports **borderless windows with transparent backgrounds**, allowing classic WMP organic shapes.
- **LibVLCSharp:** Gives complete, battle-tested codec support (including DVD menus and CDDA) while allowing full control over UI and business logic in C#.
- **NAudio:** Allows reading raw PCM audio frames to feed real-time FFT (Fast Fourier Transform) frequency spectrum visualizers.
- **TagLibSharp:** High-speed ID3v1, ID3v2, FLAC, Vorbis, and APE metadata reader/writer.

---

## 4. Skinning Engine (`.reconskin`)

Classic Windows Media Player skins (.wmz) were beloved because they broke out of rectangular OS window boxes into custom shapes, metallic textures, and illuminated LED displays.

### 4.1 Skin Package Structure
A `.reconskin` file is a standard ZIP archive containing:

```
MyCustomSkin.reconskin
├── manifest.json          # Metadata, author, window dimensions, shape mode
├── layout.xaml            # Declarative layout of buttons, sliders, panels
├── themes/
│   ├── default.xaml       # Color brushes and theme resources
│   └── midnight.xaml      # Optional theme variants (like WMP color chooser)
├── slices/
│   ├── window_mask.png    # Alpha mask defining transparent window cutouts
│   ├── background.png     # Base player chassis texture
│   ├── buttons_play.png   # 4-state sprite (Normal, Hover, Pressed, Disabled)
│   ├── slider_thumb.png   # Scrubber and volume sliders
│   └── eq_knobs.png       # Rotational knob spritesheet
└── visualizers/
    └── spectrum.frag      # Optional custom GLSL fragment shader
```

### 4.2 Manifest Example (`manifest.json`)
```json
{
  "name": "CyberRecon Silver",
  "version": "1.0",
  "author": "Recon Apps Dev",
  "window": {
    "width": 640,
    "height": 420,
    "transparent": true,
    "shapeMask": "slices/window_mask.png",
    "canResize": false
  },
  "capabilities": {
    "hasEqualizer": true,
    "hasVisualizer": true,
    "hasPlaylistDrawer": true
  }
}
```

### 4.3 Runtime Skin Switching
In C#, the `SkinManager` loads the `.reconskin` package into memory:
1. Extracts asset streams into Avalonia `Bitmap` and `ImageBrush` resources.
2. Applies the `window_mask.png` as an Avalonia `Visual.OpacityMask`.
3. Instantiates the `layout.xaml` dynamically into the main content control.
4. Binds all controls automatically to the active `PlayerViewModel` commands (`PlayCommand`, `PauseCommand`, `SeekCommand`, `Volume`).

---

## 5. Modular Plugin System

To prevent monolithic code bloat, all non-core features connect via C# interfaces:

```csharp
namespace ReconMediaPlayer.Contracts;

// 1. Visualizer Plugin Interface
public interface IVisualizerPlugin
{
    string Name { get; }
    void Initialize(int sampleRate, int channels);
    void RenderFrame(float[] fftData, float[] waveformData, object drawingContext);
}

// 2. Audio DSP Plugin Interface
public interface IAudioDspPlugin
{
    string Name { get; }
    void ProcessSamples(Span<float> buffer, int channels);
}

// 3. Metadata Scraper Plugin Interface
public interface IMetadataProvider
{
    Task<TrackMetadata?> FetchMetadataAsync(string artist, string title);
    Task<byte[]?> FetchAlbumArtAsync(string artist, string album);
    Task<string?> FetchLyricsAsync(string artist, string title);
}
```

---

## 6. Library & Playlist Features

1. **Local Media Watcher:** Monitors folders (e.g. `Music`, `Videos`, custom directories) using `FileSystemWatcher` and updates the SQLite library cache in the background.
2. **Metadata Tag Editor:** In-place ID3/tag editing powered by `TagLibSharp`.
3. **Smart Playlists:** Dynamic queries (e.g., "Recently Added", "Top 50 Most Played", "Never Played", "Genre = Synthwave").
4. **Mini-Player / Compact Mode:** Quick toggle to shrink the player into a desktop widget with essential controls and track ticker.

---

## 7. Implementation Roadmap

```mermaid
gantt
    title Recon Media Player Development Milestones
    dateFormat  YYYY-MM-DD
    section Phase 1: Core Engine
    C# Solution & Project Setup       :p1_1, 2026-12-01, 7d
    LibVLCSharp Audio/Video Pipeline   :p1_2, after p1_1, 10d
    Optical Disc (CD/DVD) Integration :p1_3, after p1_2, 10d
    section Phase 2: UI & Skinning
    Avalonia Transparent Window Shell :p2_1, after p1_2, 8d
    SkinManager & .reconskin Parser   :p2_2, after p2_1, 12d
    Default Classic & Modern Skins    :p2_3, after p2_2, 10d
    section Phase 3: DSP & Visuals
    NAudio FFT & Equalizer Engine     :p3_1, after p1_3, 10d
    Visualizer OpenGL Canvas          :p3_2, after p3_1, 8d
    section Phase 4: Library & Polish
    SQLite Media Library & Playlists  :p4_1, after p2_3, 12d
    CD-Text & MusicBrainz Scraper     :p4_2, after p4_1, 8d
```

---

## 8. Directory Structure of Proposed Repository

```
ReconMediaPlayer/
├── .vscode/
│   ├── launch.json
│   ├── tasks.json
│   └── extensions.json
├── src/
│   ├── ReconMediaPlayer.App/           # Main Avalonia Executable
│   │   ├── Program.cs
│   │   ├── App.axaml / App.axaml.cs
│   │   ├── Views/MainWindow.axaml
│   │   └── ViewModels/MainViewModel.cs
│   ├── ReconMediaPlayer.Core/          # Playback & Disc Engine
│   │   ├── Engine/PlaybackController.cs
│   │   ├── Disc/OpticalDiscManager.cs
│   │   └── Audio/DspEqualizer.cs
│   ├── ReconMediaPlayer.Skinning/      # Skin Parser & Asset Binder
│   │   ├── SkinPackage.cs
│   │   └── SkinManager.cs
│   ├── ReconMediaPlayer.Library/       # Database & TagLib Indexer
│   └── ReconMediaPlayer.Contracts/     # Plugin Interfaces
├── skins/                              # Stock .reconskin packages
│   ├── ClassicWMP/
│   └── CyberRecon/
├── docs/                               # Architecture Documentation
└── MEDIA_PLAYER_SPECIFICATION.md       # This Specification
```
