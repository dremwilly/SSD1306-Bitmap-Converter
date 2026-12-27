namespace BitmapConverter.Core;

/// <summary>Color variants in which the SSD1306 displays are sold.</summary>
public enum DisplayColor
{
    /// <summary>All pixels are white.</summary>
    White,

    /// <summary>All pixels are blue.</summary>
    Blue,

    /// <summary>All pixels are yellow.</summary>
    Yellow,

    /// <summary>The first 16 rows are yellow, the others blue.</summary>
    YellowBlue,
}

/// <summary>
/// Colors of lit pixels. They only affect the preview; the image itself is always 1 bit.
/// </summary>
public static class DisplayColors
{
    /// <summary>Number of yellow rows at the top of a two-colored display.</summary>
    public const int YellowRows = 16;

    /// <summary>Color of white pixels as 0xAARRGGBB; OLEDs have a slightly cold white.</summary>
    private const uint White = 0xFFF0F8FF;

    /// <summary>Color of blue pixels as 0xAARRGGBB.</summary>
    private const uint Blue = 0xFF46AAFF;

    /// <summary>Color of yellow pixels as 0xAARRGGBB.</summary>
    private const uint Yellow = 0xFFFFD628;

    /// <summary>Returns the color of lit pixels in the given row as 0xAARRGGBB.</summary>
    public static uint GetArgb(DisplayColor color, int row) => color switch
    {
        DisplayColor.White => White,
        DisplayColor.Blue => Blue,
        DisplayColor.Yellow => Yellow,
        DisplayColor.YellowBlue => row < YellowRows ? Yellow : Blue,
        _ => throw new ArgumentOutOfRangeException(nameof(color)),
    };
}
