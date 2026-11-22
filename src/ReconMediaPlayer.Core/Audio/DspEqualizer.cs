namespace ReconMediaPlayer.Core.Audio;

public class EqualizerBand
{
    public float CenterFrequencyHz { get; init; }
    public float GainDb { get; set; } = 0.0f; // -12dB to +12dB
}

public class DspEqualizer
{
    public static readonly float[] StandardFrequencies = [
        31.0f, 62.0f, 125.0f, 250.0f, 500.0f, 1000.0f, 2000.0f, 4000.0f, 8000.0f, 16000.0f
    ];

    public List<EqualizerBand> Bands { get; } = [];
    public float PreampDb { get; set; } = 0.0f;
    public bool IsEnabled { get; set; } = true;

    public DspEqualizer()
    {
        foreach (var freq in StandardFrequencies)
        {
            Bands.Add(new EqualizerBand { CenterFrequencyHz = freq });
        }
    }

    public void Reset()
    {
        PreampDb = 0.0f;
        foreach (var band in Bands) band.GainDb = 0.0f;
    }
}
