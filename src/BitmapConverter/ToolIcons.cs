using System.Drawing.Drawing2D;

namespace BitmapConverter;

/// <summary>Access to the embedded symbols of the tool panel.</summary>
internal static class ToolIcons
{
    /// <summary>
    /// Loads a symbol and scales it. The files are larger than needed, so that the symbols stay
    /// sharp on displays with a high resolution.
    /// </summary>
    /// <param name="name">File name in the folder "Icons" without extension.</param>
    /// <param name="size">Edge length in screen pixels.</param>
    public static Bitmap Load(string name, int size)
    {
        using Stream stream = typeof(ToolIcons).Assembly.GetManifestResourceStream($"Icons.{name}.png")
            ?? throw new ArgumentException($"There is no symbol '{name}'.", nameof(name));
        using var source = new Bitmap(stream);

        var scaled = new Bitmap(size, size);
        using Graphics graphics = Graphics.FromImage(scaled);
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        graphics.DrawImage(source, new Rectangle(0, 0, size, size));
        return scaled;
    }
}
