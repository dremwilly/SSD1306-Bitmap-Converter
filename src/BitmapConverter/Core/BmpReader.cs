using System.Buffers.Binary;

namespace BitmapConverter.Core;

/// <summary>
/// Reads uncompressed 1-bit Windows BMP files of exactly 128x64 pixels.
/// Anything else is rejected; the image is never scaled or thresholded.
/// </summary>
public static class BmpReader
{
    /// <summary>Size of the BITMAPFILEHEADER in bytes.</summary>
    private const int FileHeaderSize = 14;

    /// <summary>Size of the old OS/2 BITMAPCOREHEADER in bytes.</summary>
    private const int CoreHeaderSize = 12;

    /// <summary>
    /// Size of the BITMAPINFOHEADER in bytes. The newer V4 and V5 headers only append fields.
    /// </summary>
    private const int InfoHeaderSize = 40;

    /// <summary>
    /// Parses a BMP file. The lighter palette color is mapped to "pixel on".
    /// </summary>
    /// <param name="file">Complete content of the BMP file.</param>
    /// <exception cref="BitmapFormatException">
    /// The file is damaged or not a 1-bit 128x64 BMP.
    /// </exception>
    public static MonoBitmap Read(ReadOnlySpan<byte> file)
    {
        if (file.Length < FileHeaderSize + CoreHeaderSize || file[0] != 'B' || file[1] != 'M')
        {
            throw new BitmapFormatException(() => Texts.NotABmp);
        }

        uint pixelOffset = BinaryPrimitives.ReadUInt32LittleEndian(file[10..]);
        uint headerSize = BinaryPrimitives.ReadUInt32LittleEndian(file[14..]);
        ReadOnlySpan<byte> header = file[FileHeaderSize..];

        long width, height;
        int bitsPerPixel;
        uint compression = 0;
        int paletteEntrySize;

        if (headerSize == CoreHeaderSize)
        {
            width = BinaryPrimitives.ReadUInt16LittleEndian(header[4..]);
            height = BinaryPrimitives.ReadUInt16LittleEndian(header[6..]);
            bitsPerPixel = BinaryPrimitives.ReadUInt16LittleEndian(header[10..]);
            paletteEntrySize = 3; // RGBTRIPLE
        }
        else if (headerSize >= InfoHeaderSize && headerSize <= header.Length)
        {
            width = BinaryPrimitives.ReadInt32LittleEndian(header[4..]);
            height = BinaryPrimitives.ReadInt32LittleEndian(header[8..]);
            bitsPerPixel = BinaryPrimitives.ReadUInt16LittleEndian(header[14..]);
            compression = BinaryPrimitives.ReadUInt32LittleEndian(header[16..]);
            paletteEntrySize = 4; // RGBQUAD
        }
        else
        {
            throw new BitmapFormatException(() => Texts.UnsupportedBmpHeader);
        }

        // A negative height marks a top-down image; the default is bottom-up.
        bool topDown = height < 0;
        height = Math.Abs(height);

        if (width != MonoBitmap.Width || height != MonoBitmap.Height)
        {
            throw new BitmapFormatException(() => Texts.WrongImageSize(width, height));
        }

        if (bitsPerPixel != 1)
        {
            throw new BitmapFormatException(() => Texts.WrongColorDepth(bitsPerPixel));
        }

        if (compression != 0)
        {
            throw new BitmapFormatException(() => Texts.CompressedBmp);
        }

        // BMP rows are padded to 4 bytes. 128 pixels are 16 bytes, so there is no padding here.
        int paletteOffset = FileHeaderSize + (int)headerSize;
        if (paletteOffset + 2 * paletteEntrySize > file.Length ||
            (long)pixelOffset + MonoBitmap.ByteCount > file.Length)
        {
            throw new BitmapFormatException(() => Texts.IncompleteBmp);
        }

        // Bit values are palette indices, so the palette decides which one is the light color.
        int luminance0 = Luminance(file[paletteOffset..]);
        int luminance1 = Luminance(file[(paletteOffset + paletteEntrySize)..]);
        bool zeroIsOn = luminance0 > luminance1;

        var data = new byte[MonoBitmap.ByteCount];
        ReadOnlySpan<byte> pixels = file.Slice((int)pixelOffset, MonoBitmap.ByteCount);
        for (int y = 0; y < MonoBitmap.Height; y++)
        {
            int sourceRow = topDown ? y : MonoBitmap.Height - 1 - y;
            pixels.Slice(sourceRow * MonoBitmap.BytesPerRow, MonoBitmap.BytesPerRow)
                  .CopyTo(data.AsSpan(y * MonoBitmap.BytesPerRow));
        }

        var bitmap = new MonoBitmap(data);
        return zeroIsOn ? bitmap.Invert() : bitmap;
    }

    /// <summary>Integer luminance (ITU-R BT.601, scaled by 1000) of a BGR palette entry.</summary>
    private static int Luminance(ReadOnlySpan<byte> bgr) => 114 * bgr[0] + 587 * bgr[1] + 299 * bgr[2];
}
