namespace ReconMediaPlayer.Contracts;

public interface IVisualizerPlugin : IPlayerPlugin
{
    void OnAudioFftData(float[] frequencyData, float[] waveform);
    void Render(object drawingSurface);
}
