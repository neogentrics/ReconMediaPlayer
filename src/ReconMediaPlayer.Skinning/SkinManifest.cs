using System.Text.Json.Serialization;

namespace ReconMediaPlayer.Skinning;

public class SkinWindowConfig
{
    [JsonPropertyName("width")]
    public int Width { get; set; } = 640;

    [JsonPropertyName("height")]
    public int Height { get; set; } = 420;

    [JsonPropertyName("transparent")]
    public bool Transparent { get; set; } = true;

    [JsonPropertyName("shapeMask")]
    public string? ShapeMask { get; set; }
}

public class SkinManifest
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "Default Skin";

    [JsonPropertyName("version")]
    public string Version { get; set; } = "1.0";

    [JsonPropertyName("author")]
    public string Author { get; set; } = "Recon Team";

    [JsonPropertyName("window")]
    public SkinWindowConfig Window { get; set; } = new();
}
