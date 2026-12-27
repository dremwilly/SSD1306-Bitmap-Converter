namespace BitmapConverter.Core;

/// <summary>
/// A 128x64 1-bit image in the memory layout expected by the firmware
/// (identical to the image2cpp "horizontal - 1 bit per pixel" output):
/// rows from top to bottom, 16 bytes per row, 8 horizontal pixels per byte,
/// most significant bit = leftmost pixel, 1 = pixel on.
/// Instances are immutable, so they can be shared freely, e.g. by undo histories.
/// </summary>
public sealed class MonoBitmap
{
    /// <summary>Display width in pixels.</summary>
    public const int Width = 128;

    /// <summary>Display height in pixels.</summary>
    public const int Height = 64;

    /// <summary>Number of bytes per pixel row.</summary>
    public const int BytesPerRow = Width / 8;

    /// <summary>Total size of the image data in bytes (1024).</summary>
    public const int ByteCount = BytesPerRow * Height;

    /// <summary>A bitmap with all pixels off.</summary>
    public static readonly MonoBitmap Empty = new(new byte[ByteCount]);

    /// <summary>Packed pixels; never modified after construction.</summary>
    private readonly byte[] _data;

    /// <summary>Creates a bitmap from packed pixel data. The data is copied.</summary>
    /// <exception cref="ArgumentException">The data is not exactly 1024 bytes long.</exception>
    public MonoBitmap(ReadOnlySpan<byte> data)
    {
        if (data.Length != ByteCount)
        {
            throw new ArgumentException($"Expected {ByteCount} bytes, got {data.Length}.", nameof(data));
        }

        _data = data.ToArray();
    }

    /// <summary>Packed pixel data in display order.</summary>
    public ReadOnlySpan<byte> Data => _data;

    /// <summary>Returns true if the pixel at the given position is on.</summary>
    public bool GetPixel(int x, int y)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(x);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(x, Width);
        ArgumentOutOfRangeException.ThrowIfNegative(y);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(y, Height);

        return (_data[y * BytesPerRow + x / 8] & (0x80 >> (x % 8))) != 0;
    }

    /// <summary>Returns true if both bitmaps show the same pixels.</summary>
    public bool ContentEquals(MonoBitmap other) => _data.AsSpan().SequenceEqual(other._data);

    /// <summary>Returns a copy with every pixel toggled.</summary>
    public MonoBitmap Invert()
    {
        var inverted = new byte[ByteCount];
        for (int i = 0; i < ByteCount; i++)
        {
            inverted[i] = (byte)~_data[i];
        }

        return new MonoBitmap(inverted);
    }
}
