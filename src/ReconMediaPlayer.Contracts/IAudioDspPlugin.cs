namespace ReconMediaPlayer.Contracts;

public interface IAudioDspPlugin : IPlayerPlugin
{
    void ProcessBuffer(Span<float> pcmSamples, int channels, int sampleRate);
}
