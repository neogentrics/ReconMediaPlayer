using System.IO.Compression;
using System.Text.Json;

namespace ReconMediaPlayer.Skinning;

public class SkinPackage
{
    public required SkinManifest Manifest { get; init; }
    public Dictionary<string, byte[]> Assets { get; } = [];
}

public class SkinManager
{
    public static SkinPackage LoadSkinFromZip(string skinPath)
    {
        using var zip = ZipFile.OpenRead(skinPath);
        var manifestEntry = zip.GetEntry("manifest.json") 
            ?? throw new FileNotFoundException("Skin archive missing manifest.json");

        using var stream = manifestEntry.Open();
        var manifest = JsonSerializer.Deserialize<SkinManifest>(stream) 
            ?? throw new InvalidOperationException("Failed to deserialize skin manifest");

        var pkg = new SkinPackage { Manifest = manifest };

        foreach (var entry in zip.Entries)
        {
            if (entry.FullName.EndsWith("/")) continue;
            using var s = entry.Open();
            using var ms = new MemoryStream();
            s.CopyTo(ms);
            pkg.Assets[entry.FullName] = ms.ToArray();
        }

        return pkg;
    }
}
