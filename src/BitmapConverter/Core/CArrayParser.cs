using System.Globalization;
using System.Text.RegularExpressions;

namespace BitmapConverter.Core;

/// <summary>One array found in a C source file.</summary>
/// <param name="Name">Array name, exactly as in the file.</param>
/// <param name="Title">Image title of the comment line, or the name if there is none.</param>
/// <param name="Bitmap">The image, or null if the array is not usable.</param>
/// <param name="Error">Returns the reason why the array is not usable in the current language, otherwise null.</param>
public sealed record ParsedArray(string Name, string Title, MonoBitmap? Bitmap, Func<string>? Error);

/// <summary>
/// Reads byte arrays from C sources such as the output of this program or of image2cpp.
/// This is no full C parser: macros and conditional compilation are not evaluated.
/// </summary>
public static partial class CArrayParser
{
    /// <summary>
    /// Matches an optional image2cpp comment line followed by the definition of a byte array.
    /// The definition has to start at the beginning of a line, which skips definitions that are
    /// commented out with "//".
    /// </summary>
    [GeneratedRegex(
        @"(?:^[ \t]*//[ \t]*'(?<title>[^\r\n]*)',[ \t]*\d+x\d+px[ \t]*\r?\n)?" +
        @"^[ \t]*(?:(?:static|const|extern)\s+)*(?:unsigned\s+char|uint8_t)\s+(?:const\s+)?" +
        @"(?<name>\w+)\s*\[[^\]]*\]\s*(?:PROGMEM\s*)?=\s*\{(?<data>[^}]*)\}[ \t]*;[ \t]*(?:\r?\n)?",
        RegexOptions.Multiline)]
    private static partial Regex ArrayRegex();

    /// <summary>Matches C line and block comments, which may appear between the array values.</summary>
    [GeneratedRegex(@"//[^\r\n]*|/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex CommentRegex();

    /// <summary>Returns all byte arrays in file order, including those with a wrong size.</summary>
    public static IReadOnlyList<ParsedArray> Parse(string source) =>
        [.. ArrayRegex().Matches(source).Select(ToArray)];

    /// <summary>
    /// Returns true if the source contains anything besides array blocks, i.e. something that
    /// would be lost if the file was replaced by generated blocks.
    /// </summary>
    public static bool ContainsOtherCode(string source) =>
        !string.IsNullOrWhiteSpace(ArrayRegex().Replace(source, string.Empty));

    /// <summary>
    /// Converts one match. Problems are reported in the result instead of throwing,
    /// so that one bad array does not prevent the others from being loaded.
    /// </summary>
    private static ParsedArray ToArray(Match match)
    {
        string name = match.Groups["name"].Value;
        string title = match.Groups["title"].Success ? match.Groups["title"].Value : name;

        string[] values = CommentRegex().Replace(match.Groups["data"].Value, " ")
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var data = new byte[values.Length];
        for (int i = 0; i < values.Length; i++)
        {
            string value = values[i];
            if (!TryParseByte(value, out data[i]))
            {
                return new ParsedArray(name, title, null, () => Texts.InvalidArrayValue(value));
            }
        }

        return data.Length == MonoBitmap.ByteCount
            ? new ParsedArray(name, title, new MonoBitmap(data), null)
            : new ParsedArray(name, title, null, () => Texts.WrongArraySize(data.Length));
    }

    /// <summary>Parses a hexadecimal (0x..), binary (0b..) or decimal literal.</summary>
    private static bool TryParseByte(string text, out byte value)
    {
        if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
        {
            return byte.TryParse(text.AsSpan(2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out value);
        }

        if (text.StartsWith("0b", StringComparison.OrdinalIgnoreCase))
        {
            return byte.TryParse(text.AsSpan(2), NumberStyles.AllowBinarySpecifier, CultureInfo.InvariantCulture, out value);
        }

        return byte.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value);
    }
}
