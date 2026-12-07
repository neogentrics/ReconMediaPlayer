# Formats tried

An automated test makes a three-second file of each with ffmpeg, plays it, and checks that the sound (and the picture) is really decoded. It runs on every change, on Windows (with the trimmed engine we ship, VLC 3.0.24), Linux and Mac (with an installed VLC).

| File | Inside | Result |
|---|---|---|
| `.wav`, `.aiff` | uncompressed sound | Works |
| `.mp3` | MP3 | Works |
| `.m4a`, `.m4b` | AAC | Works |
| `.flac` | FLAC | Works |
| `.ogg` | Vorbis | Works |
| `.opus` | Opus | Works |
| `.wma` | Windows Media Audio 2 | Works |
| `.ac3` | Dolby Digital (AC-3) on its own | **Fails on Windows** (the part that reads it is GPL); works on Linux and Mac |
| `.mp4` | H.264 and AAC | Works |
| `.mkv` | HEVC and Opus; AV1 and FLAC | Works |
| `.webm` | VP9 and Opus | Works |
| `.mov` | H.264 and uncompressed sound | Works |
| `.avi` | MPEG-4 and MP3; uncompressed | Works |
| `.wmv` | Windows Media Video 8 | Works |
| `.mpg` | MPEG-2 and MPEG audio | Works |
| `.ts` | H.264 and AC-3 | Works |
| `.flv` | H.264 and AAC | Works |
| `.mkv`, `.vob` | AC-3 sound with a picture | Works |
| `.ogv` | Theora and Vorbis | Works |

The Mac test can't make Ogg Vorbis, Theora or AV1 files, so those three are untried on Mac.

Anything else the engine can read will probably play, but has not been tried and isn't promised (decision 5). Not in the alpha: tracker, game and MIDI music, discs and web addresses.
