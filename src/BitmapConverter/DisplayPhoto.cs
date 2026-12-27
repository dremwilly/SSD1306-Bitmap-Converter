using BitmapConverter.Core;
using System.ComponentModel;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace BitmapConverter;

/// <summary>
/// Shows an image in original size on the photo of a 0.96" SSD1306 module, in the pixel color of
/// the selected display variant. One display pixel is always exactly one screen pixel.
/// </summary>
internal sealed class DisplayPhoto : Control
{
    /// <summary>
    /// Position of the active display area within the photo. The photo was scaled so that this
    /// area is exactly 128 x 64 pixels.
    /// </summary>
    private static readonly Point ActiveArea = new(16, 44);

    /// <summary>Photo of the module with the display switched off.</summary>
    private readonly Bitmap _photo = LoadPhoto();

    /// <summary>Backing field of <see cref="Bitmap"/>.</summary>
    private MonoBitmap? _bitmap;

    /// <summary>Backing field of <see cref="Color"/>.</summary>
    private DisplayColor _color;

    /// <summary>Creates the control with flicker-free painting.</summary>
    public DisplayPhoto()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    /// <summary>The image to show, or null for a display that is switched off.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public MonoBitmap? Bitmap
    {
        get => _bitmap;
        set
        {
            _bitmap = value;
            Invalidate();
        }
    }

    /// <summary>Color variant of the display.</summary>
    [DefaultValue(DisplayColor.White)]
    public DisplayColor Color
    {
        get => _color;
        set
        {
            _color = value;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        // Sizes are given explicitly, because GDI+ would otherwise scale by the DPI of the images.
        var photoArea = new Rectangle((ClientSize.Width - _photo.Width) / 2, 0, _photo.Width, _photo.Height);
        e.Graphics.DrawImage(_photo, photoArea);

        if (_bitmap is not null)
        {
            using Bitmap pixels = CreateImage(_bitmap, _color);
            e.Graphics.DrawImage(pixels, new Rectangle(
                photoArea.Left + ActiveArea.X, photoArea.Top + ActiveArea.Y, pixels.Width, pixels.Height));
        }
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _photo.Dispose();
        }

        base.Dispose(disposing);
    }

    /// <summary>Creates an image of the lit pixels; all others are transparent.</summary>
    private static Bitmap CreateImage(MonoBitmap bitmap, DisplayColor color)
    {
        var pixels = new int[MonoBitmap.Width * MonoBitmap.Height];
        for (int y = 0; y < MonoBitmap.Height; y++)
        {
            int argb = unchecked((int)DisplayColors.GetArgb(color, y));
            for (int x = 0; x < MonoBitmap.Width; x++)
            {
                if (bitmap.GetPixel(x, y))
                {
                    pixels[y * MonoBitmap.Width + x] = argb;
                }
            }
        }

        // With 32 bits per pixel the rows have no padding, so all of them can be copied at once.
        var image = new Bitmap(MonoBitmap.Width, MonoBitmap.Height, PixelFormat.Format32bppArgb);
        BitmapData target = image.LockBits(
            new Rectangle(Point.Empty, image.Size), ImageLockMode.WriteOnly, image.PixelFormat);
        Marshal.Copy(pixels, 0, target.Scan0, pixels.Length);
        image.UnlockBits(target);
        return image;
    }

    /// <summary>Loads the embedded photo.</summary>
    private static Bitmap LoadPhoto()
    {
        using Stream stream = typeof(DisplayPhoto).Assembly.GetManifestResourceStream("Display.png")
            ?? throw new InvalidOperationException("The embedded photo is missing.");
        using var source = new Bitmap(stream);
        return new Bitmap(source); // the copy does not depend on the stream
    }
}
