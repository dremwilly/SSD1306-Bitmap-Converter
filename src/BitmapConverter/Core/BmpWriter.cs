using System.Buffers.Binary;

namespace BitmapConverter.Core;

/// <summary>Writes uncompressed 1-bit Windows BMP files with a black/white palette.</summary>
public static class BmpWriter
{
    /// <summary>Size of the BITMAPINFOHEADER in bytes.</summary>
    private const int InfoHeaderSize = 40;

    /// <summary>Position of the palette, directly behind both headers.</summary>
    private const int PaletteOffset = 14 + InfoHeaderSize;

    /// <summary>Position of the pixel data, behind the two palette entries of 4 bytes each.</summary>
    private const int PixelOffset = PaletteOffset + 2 * 4;

    /// <summary>Creates the complete file content.</summary>
    public static byte[] Write(MonoBitmap bitmap)
    {
        var file = new byte[PixelOffset + MonoBitmap.ByteCount];

        // BITMAPFILEHEADER
        file[0] = (byte)'B';
        file[1] = (byte)'M';
        WriteInt32(2, file.Length);
        WriteInt32(10, PixelOffset);

        // BITMAPINFOHEADER; all fields not listed here stay 0
        WriteInt32(14, InfoHeaderSize);
        WriteInt32(18, MonoBitmap.Width);
        WriteInt32(22, MonoBitmap.Height); // positive: rows are stored bottom-up
        file[26] = 1;                      // planes
        file[28] = 1;                      // bits per pixel
        WriteInt32(34, MonoBitmap.ByteCount);

        // Palette: index 0 = black (already zero), index 1 = white
        file.AsSpan(PaletteOffset + 4, 3).Fill(0xFF);

        for (int y = 0; y < MonoBitmap.Height; y++)
        {
            int targetRow = MonoBitmap.Height - 1 - y;
            bitmap.Data.Slice(y * MonoBitmap.BytesPerRow, MonoBitmap.BytesPerRow)
                  .CopyTo(file.AsSpan(PixelOffset + targetRow * MonoBitmap.BytesPerRow));
        }

        return file;

        void WriteInt32(int position, int value) =>
            BinaryPrimitives.WriteInt32LittleEndian(file.AsSpan(position), value);
    }
}
