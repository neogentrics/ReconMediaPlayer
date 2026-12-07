using System.Text;

namespace ReconMediaPlayer.TestMedia;

/// <summary>
/// Writes tiny sound and picture files for the tests, so the repository never holds media.
/// Both formats are uncompressed: no encoder is needed on any system.
/// </summary>
public static class MediaFactory
{
    public const int SampleRate = 44100;

    /// <summary>A mono 16-bit WAV file holding a sine tone.</summary>
    public static void WriteWav(string path, double seconds, double frequencyHz = 440)
    {
        var samples = Tone(0, (int)(seconds * SampleRate), frequencyHz);

        using var w = new BinaryWriter(File.Create(path));
        Tag(w, "RIFF");
        w.Write(36 + samples.Length);
        Tag(w, "WAVE");
        Tag(w, "fmt ");
        w.Write(16);
        WritePcmFormat(w);
        Tag(w, "data");
        w.Write(samples.Length);
        w.Write(samples);
    }

    /// <summary>
    /// An AVI file with uncompressed 24-bit pictures and a mono tone. Each picture is one flat
    /// colour that changes every second (red, green, blue, ...), so a test can tell where it is.
    /// </summary>
    public static void WriteAvi(string path, double seconds, int width = 64, int height = 48, int fps = 10)
    {
        var frames = (int)(seconds * fps);
        var rowBytes = (width * 3 + 3) / 4 * 4;
        var frameBytes = rowBytes * height;
        var samplesPerFrame = SampleRate / fps;
        var audioBytes = samplesPerFrame * 2;

        var movi = Chunks(w =>
        {
            Tag(w, "movi");
            var picture = new byte[frameBytes];
            for (var i = 0; i < frames; i++)
            {
                FillColour(picture, rowBytes, width, height, i / fps % 3);
                Chunk(w, "00db", picture);
                Chunk(w, "01wb", Tone(i * samplesPerFrame, samplesPerFrame, 440));
            }
        });

        var index = Chunks(w =>
        {
            var offset = 4;
            for (var i = 0; i < frames; i++)
            {
                foreach (var (id, size) in new[] { ("00db", frameBytes), ("01wb", audioBytes) })
                {
                    Tag(w, id);
                    w.Write(0x10); // key frame
                    w.Write(offset);
                    w.Write(size);
                    offset += 8 + size;
                }
            }
        });

        var header = Chunks(w =>
        {
            Tag(w, "hdrl");
            Chunk(w, "avih", Chunks(h =>
            {
                h.Write(1_000_000 / fps);
                h.Write((frameBytes + audioBytes) * fps);
                h.Write(0);
                h.Write(0x10); // has an index
                h.Write(frames);
                h.Write(0);
                h.Write(2); // streams
                h.Write(frameBytes);
                h.Write(width);
                h.Write(height);
                h.Write(new byte[16]);
            }));
            Chunk(w, "LIST", Chunks(l =>
            {
                Tag(l, "strl");
                Chunk(l, "strh", StreamHeader("vids", "DIB ", 1, fps, frames, frameBytes, 0, width, height));
                Chunk(l, "strf", Chunks(f =>
                {
                    f.Write(40);
                    f.Write(width);
                    f.Write(height);
                    f.Write((short)1);
                    f.Write((short)24);
                    f.Write(0); // uncompressed
                    f.Write(frameBytes);
                    f.Write(new byte[16]);
                }));
            }));
            Chunk(w, "LIST", Chunks(l =>
            {
                Tag(l, "strl");
                Chunk(l, "strh", StreamHeader("auds", "\0\0\0\0", 1, SampleRate, frames * samplesPerFrame, audioBytes, 2, 0, 0));
                Chunk(l, "strf", Chunks(WritePcmFormat));
            }));
        });

        var body = Chunks(w =>
        {
            Tag(w, "AVI ");
            Chunk(w, "LIST", header);
            Chunk(w, "LIST", movi);
            Chunk(w, "idx1", index);
        });

        using var file = new BinaryWriter(File.Create(path));
        Chunk(file, "RIFF", body);
    }

    private static byte[] StreamHeader(string type, string handler, int scale, int rate, int length,
        int bufferSize, int sampleSize, int width, int height) => Chunks(w =>
    {
        Tag(w, type);
        Tag(w, handler);
        w.Write(0);
        w.Write(0);
        w.Write(0);
        w.Write(scale);
        w.Write(rate);
        w.Write(0);
        w.Write(length);
        w.Write(bufferSize);
        w.Write(-1);
        w.Write(sampleSize);
        w.Write((short)0);
        w.Write((short)0);
        w.Write((short)width);
        w.Write((short)height);
    });

    private static void WritePcmFormat(BinaryWriter w)
    {
        w.Write((short)1); // PCM
        w.Write((short)1); // mono
        w.Write(SampleRate);
        w.Write(SampleRate * 2);
        w.Write((short)2);
        w.Write((short)16);
    }

    private static byte[] Tone(int firstSample, int count, double frequencyHz)
    {
        var bytes = new byte[count * 2];
        for (var i = 0; i < count; i++)
        {
            var value = (short)(Math.Sin(2 * Math.PI * frequencyHz * (firstSample + i) / SampleRate) * 8000);
            BitConverter.TryWriteBytes(bytes.AsSpan(i * 2), value);
        }
        return bytes;
    }

    private static void FillColour(byte[] picture, int rowBytes, int width, int height, int which)
    {
        Array.Clear(picture);
        var channel = 2 - which; // stored as blue, green, red
        for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
                picture[y * rowBytes + x * 3 + channel] = 255;
    }

    private static byte[] Chunks(Action<BinaryWriter> write)
    {
        using var stream = new MemoryStream();
        using (var w = new BinaryWriter(stream, Encoding.ASCII, leaveOpen: true))
            write(w);
        return stream.ToArray();
    }

    private static void Chunk(BinaryWriter w, string id, byte[] data)
    {
        Tag(w, id);
        w.Write(data.Length);
        w.Write(data);
        if (data.Length % 2 != 0) w.Write((byte)0);
    }

    private static void Tag(BinaryWriter w, string tag) => w.Write(Encoding.ASCII.GetBytes(tag));
}
