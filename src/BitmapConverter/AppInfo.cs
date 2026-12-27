namespace BitmapConverter;

/// <summary>General information about the program.</summary>
internal static class AppInfo
{
    /// <summary>
    /// Version number such as "2.9.1". It is defined only once, by the property "Version" of the
    /// project file.
    /// </summary>
    public static string Version { get; } =
        typeof(AppInfo).Assembly.GetName().Version?.ToString(3) ?? string.Empty;
}
