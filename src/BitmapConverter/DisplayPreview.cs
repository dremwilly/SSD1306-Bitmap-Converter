using BitmapConverter.Core;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace BitmapConverter;

/// <summary>
/// Shows a <see cref="MonoBitmap"/> the way it appears on the display (lit pixels white on black),
/// scaled by the largest integer factor that fits.
/// </summary>
internal class DisplayPreview : Control
{
    /// <summary>Smallest scale at which the grid still leaves enough of the pixels visible.</summary>
    private const int MinGridScale = 4;

    /// <summary>Backing field of <see cref="Bitmap"/>.</summary>
    private MonoBitmap? _bitmap;

    /// <summary>Backing field of <see cref="ShowGrid"/>.</summary>
    private bool _showGrid;

    /// <summary>Creates the control with flicker-free painting.</summary>
    public DisplayPreview()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    /// <summary>Raised when another image is shown, also while the user is drawing.</summary>
    public event EventHandler? BitmapChanged;

    /// <summary>The image to show, or null for an empty display.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public MonoBitmap? Bitmap
    {
        get => _bitmap;
        set
        {
            if (!ReferenceEquals(_bitmap, value))
            {
                _bitmap = value;
                Invalidate();
                BitmapChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>Shows lines between the pixels, with a stronger line every 8 pixels.</summary>
    [DefaultValue(false)]
    public bool ShowGrid
    {
        get => _showGrid;
        set
        {
            _showGrid = value;
            Invalidate();
        }
    }

    /// <summary>Edge length of one display pixel in screen pixels.</summary>
    private int PixelScale => Math.Max(1, Math.Min(
        ClientSize.Width / MonoBitmap.Width, ClientSize.Height / MonoBitmap.Height));

    /// <summary>Upper left corner of the centered image.</summary>
    private Point Origin => new(
        (ClientSize.Width - MonoBitmap.Width * PixelScale) / 2,
        (ClientSize.Height - MonoBitmap.Height * PixelScale) / 2);

    /// <summary>
    /// Converts a mouse position to a display pixel. The result may lie outside of the display.
    /// </summary>
    protected Point ToPixel(Point location) => new(
        (int)Math.Floor((location.X - Origin.X) / (double)PixelScale),
        (int)Math.Floor((location.Y - Origin.Y) / (double)PixelScale));

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        var area = new Rectangle(Origin, new Size(MonoBitmap.Width * PixelScale, MonoBitmap.Height * PixelScale));
        if (_bitmap is null)
        {
            e.Graphics.FillRectangle(Brushes.Black, area);
            return;
        }

        using (Bitmap image = CreateImage(_bitmap))
        {
            e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half; // do not cut off half of the first pixel
            e.Graphics.DrawImage(image, area);
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Default;
        }

        if (_showGrid && PixelScale >= MinGridScale)
        {
            DrawGrid(e.Graphics, area);
        }
    }

    /// <summary>
    /// Creates a GDI+ image. Its 1-bit format has the same layout as <see cref="MonoBitmap"/>
    /// and its default palette is black/white, so the rows can be copied directly.
    /// </summary>
    private static Bitmap CreateImage(MonoBitmap bitmap)
    {
        var image = new Bitmap(MonoBitmap.Width, MonoBitmap.Height, PixelFormat.Format1bppIndexed);
        BitmapData target = image.LockBits(
            new Rectangle(Point.Empty, image.Size), ImageLockMode.WriteOnly, image.PixelFormat);
        byte[] data = bitmap.Data.ToArray();
        for (int y = 0; y < MonoBitmap.Height; y++)
        {
            Marshal.Copy(data, y * MonoBitmap.BytesPerRow, target.Scan0 + y * target.Stride, MonoBitmap.BytesPerRow);
        }

        image.UnlockBits(target);
        return image;
    }

    /// <summary>Draws the grid lines over the scaled image.</summary>
    private void DrawGrid(Graphics graphics, Rectangle area)
    {
        using var minor = new Pen(Color.FromArgb(70, 70, 70));
        using var major = new Pen(Color.FromArgb(0, 120, 215));

        // Two passes keep the 8-pixel lines on top of the others.
        foreach (bool drawMajor in new[] { false, true })
        {
            Pen pen = drawMajor ? major : minor;
            for (int x = 1; x < MonoBitmap.Width; x++)
            {
                if (x % 8 == 0 == drawMajor)
                {
                    int left = area.Left + x * PixelScale;
                    graphics.DrawLine(pen, left, area.Top, left, area.Bottom - 1);
                }
            }

            for (int y = 1; y < MonoBitmap.Height; y++)
            {
                if (y % 8 == 0 == drawMajor)
                {
                    int top = area.Top + y * PixelScale;
                    graphics.DrawLine(pen, area.Left, top, area.Right - 1, top);
                }
            }
        }
    }
}
