namespace BitmapConverter;

/// <summary>Access to the application icon embedded in the assembly.</summary>
internal static class AppIcon
{
    /// <summary>Loads the icon with all its sizes, for use as a window icon.</summary>
    public static Icon Load()
    {
        using Stream stream = Open();
        return new Icon(stream);
    }

    /// <summary>Loads the image that fits the given edge length best.</summary>
    public static Bitmap LoadImage(int size)
    {
        using Stream stream = Open();
        using var icon = new Icon(stream, size, size);
        return icon.ToBitmap();
    }

    /// <summary>Opens the embedded icon file. The caller has to dispose the stream.</summary>
    private static Stream Open() =>
        typeof(AppIcon).Assembly.GetManifestResourceStream("App.ico")
        ?? throw new InvalidOperationException("The embedded icon is missing.");
}
