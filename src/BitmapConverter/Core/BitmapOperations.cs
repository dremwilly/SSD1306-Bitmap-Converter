namespace BitmapConverter.Core;

/// <summary>
/// Drawing functions of the pixel editor. Every function returns a new bitmap and leaves the
/// source unchanged. Coordinates outside of the bitmap are allowed and simply clipped.
/// </summary>
public static class BitmapOperations
{
    /// <summary>Draws a straight line (Bresenham), including both end points.</summary>
    /// <param name="source">Bitmap to draw on.</param>
    /// <param name="x0">Start column.</param>
    /// <param name="y0">Start row.</param>
    /// <param name="x1">End column.</param>
    /// <param name="y1">End row.</param>
    /// <param name="size">Edge length of the square pen in pixels.</param>
    /// <param name="on">True sets pixels, false clears them.</param>
    public static MonoBitmap DrawLine(MonoBitmap source, int x0, int y0, int x1, int y1, int size, bool on)
    {
        byte[] data = source.Data.ToArray();
        PlotLine(data, x0, y0, x1, y1, size, on);
        return new MonoBitmap(data);
    }

    /// <summary>Draws the outline of a rectangle given by two opposite corners.</summary>
    public static MonoBitmap DrawRectangle(MonoBitmap source, int x0, int y0, int x1, int y1, int size, bool on)
    {
        byte[] data = source.Data.ToArray();
        PlotLine(data, x0, y0, x1, y0, size, on);
        PlotLine(data, x1, y0, x1, y1, size, on);
        PlotLine(data, x1, y1, x0, y1, size, on);
        PlotLine(data, x0, y1, x0, y0, size, on);
        return new MonoBitmap(data);
    }

    /// <summary>Draws the outline of a circle (midpoint algorithm). Radius 0 is a single pen dot.</summary>
    /// <param name="source">Bitmap to draw on.</param>
    /// <param name="centerX">Column of the center pixel.</param>
    /// <param name="centerY">Row of the center pixel.</param>
    /// <param name="radius">Distance from the center pixel to the outline in pixels.</param>
    /// <param name="size">Edge length of the square pen in pixels.</param>
    /// <param name="on">True sets pixels, false clears them.</param>
    public static MonoBitmap DrawCircle(MonoBitmap source, int centerX, int centerY, int radius, int size, bool on)
    {
        byte[] data = source.Data.ToArray();
        int x = radius;
        int y = 0;
        int error = 1 - radius;

        // Calculate one eighth of the circle and mirror it to the other seven.
        while (x >= y)
        {
            PlotPen(data, centerX + x, centerY + y, size, on);
            PlotPen(data, centerX - x, centerY + y, size, on);
            PlotPen(data, centerX + x, centerY - y, size, on);
            PlotPen(data, centerX - x, centerY - y, size, on);
            PlotPen(data, centerX + y, centerY + x, size, on);
            PlotPen(data, centerX - y, centerY + x, size, on);
            PlotPen(data, centerX + y, centerY - x, size, on);
            PlotPen(data, centerX - y, centerY - x, size, on);

            y++;
            if (error < 0)
            {
                error += 2 * y + 1;
            }
            else
            {
                x--;
                error += 2 * (y - x) + 1;
            }
        }

        return new MonoBitmap(data);
    }

    /// <summary>
    /// Fills the area of equal pixels around the start point. Only horizontal and vertical
    /// neighbors are connected, so diagonal lines are closed borders.
    /// </summary>
    public static MonoBitmap Fill(MonoBitmap source, int x, int y, bool on)
    {
        if (!Contains(x, y) || source.GetPixel(x, y) == on)
        {
            return source;
        }

        byte[] data = source.Data.ToArray();
        var pending = new Stack<(int X, int Y)>();
        pending.Push((x, y));
        while (pending.TryPop(out var p))
        {
            if (!Contains(p.X, p.Y) || GetPixel(data, p.X, p.Y) == on)
            {
                continue;
            }

            SetPixel(data, p.X, p.Y, on);
            pending.Push((p.X - 1, p.Y));
            pending.Push((p.X + 1, p.Y));
            pending.Push((p.X, p.Y - 1));
            pending.Push((p.X, p.Y + 1));
        }

        return new MonoBitmap(data);
    }

    /// <summary>
    /// Moves the image. Pixels leaving the bitmap are lost, the uncovered area is off.
    /// </summary>
    public static MonoBitmap Shift(MonoBitmap source, int dx, int dy)
    {
        var data = new byte[MonoBitmap.ByteCount];
        for (int y = 0; y < MonoBitmap.Height; y++)
        {
            for (int x = 0; x < MonoBitmap.Width; x++)
            {
                if (Contains(x - dx, y - dy) && source.GetPixel(x - dx, y - dy))
                {
                    SetPixel(data, x, y, true);
                }
            }
        }

        return new MonoBitmap(data);
    }

    /// <summary>Returns true if the coordinates are inside of the bitmap.</summary>
    private static bool Contains(int x, int y) =>
        x is >= 0 and < MonoBitmap.Width && y is >= 0 and < MonoBitmap.Height;

    /// <summary>Reads a pixel from packed data. The coordinates must be inside of the bitmap.</summary>
    private static bool GetPixel(byte[] data, int x, int y) =>
        (data[y * MonoBitmap.BytesPerRow + x / 8] & (0x80 >> (x % 8))) != 0;

    /// <summary>Changes a pixel in packed data. The coordinates must be inside of the bitmap.</summary>
    private static void SetPixel(byte[] data, int x, int y, bool on)
    {
        int index = y * MonoBitmap.BytesPerRow + x / 8;
        int mask = 0x80 >> (x % 8);
        data[index] = (byte)(on ? data[index] | mask : data[index] & ~mask);
    }

    /// <summary>Draws the square pen. Even sizes extend to the right and to the bottom.</summary>
    private static void PlotPen(byte[] data, int x, int y, int size, bool on)
    {
        int offset = (size - 1) / 2;
        for (int py = y - offset; py < y - offset + size; py++)
        {
            for (int px = x - offset; px < x - offset + size; px++)
            {
                if (Contains(px, py))
                {
                    SetPixel(data, px, py, on);
                }
            }
        }
    }

    /// <summary>Draws a line into packed data by moving the pen along it (Bresenham).</summary>
    private static void PlotLine(byte[] data, int x0, int y0, int x1, int y1, int size, bool on)
    {
        int dx = Math.Abs(x1 - x0);
        int dy = -Math.Abs(y1 - y0);
        int stepX = x0 < x1 ? 1 : -1;
        int stepY = y0 < y1 ? 1 : -1;
        int error = dx + dy;

        while (true)
        {
            PlotPen(data, x0, y0, size, on);
            if (x0 == x1 && y0 == y1)
            {
                return;
            }

            int doubled = 2 * error;
            if (doubled >= dy)
            {
                error += dy;
                x0 += stepX;
            }

            if (doubled <= dx)
            {
                error += dx;
                y0 += stepY;
            }
        }
    }
}
