namespace ReconMediaPlayer.Core.Playback;

public enum MediaSourceType
{
    File,
    AudioCd,
    DvdVideo,
    NetworkStream
}

public record MediaTrack
{
    public required string PathOrUri { get; init; }
    public string Title { get; init; } = "Unknown Title";
    public string Artist { get; init; } = "Unknown Artist";
    public string Album { get; init; } = "Unknown Album";
    public TimeSpan Duration { get; init; } = TimeSpan.Zero;
    public MediaSourceType SourceType { get; init; } = MediaSourceType.File;
    public int? TrackNumber { get; init; }
    public string? Codec { get; init; }
    public string? Bitrate { get; init; }
}
