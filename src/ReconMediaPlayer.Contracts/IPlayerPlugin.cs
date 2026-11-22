namespace ReconMediaPlayer.Contracts;

public interface IPlayerPlugin
{
    string Name { get; }
    string Version { get; }
    string Author { get; }
    void Initialize();
    void Shutdown();
}
