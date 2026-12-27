using System.Text;

namespace BitmapConverter.Core;

/// <summary>
/// Generates the C array block in the format of image2cpp.
/// </summary>
public static class CArrayFormatter
{
    /// <summary>C++ keywords, which cannot be array names. Arduino sketches are compiled as C++.</summary>
    private static readonly HashSet<string> Keywords = new(
        ("alignas alignof and and_eq asm auto bitand bitor bool break case catch char char8_t char16_t " +
         "char32_t class co_await co_return co_yield compl concept const const_cast consteval constexpr " +
         "constinit continue decltype default delete do double dynamic_cast else enum explicit export " +
         "extern false float for friend goto if inline int long mutable namespace new noexcept not not_eq " +
         "nullptr operator or or_eq private protected public register reinterpret_cast requires return " +
         "short signed sizeof static static_assert static_cast struct switch template this thread_local " +
         "throw true try typedef typeid typename union unsigned using virtual void volatile wchar_t while " +
         "xor xor_eq").Split(' '),
        StringComparer.Ordinal);

    /// <summary>
    /// Creates one array block: comment line, declaration and 64 lines with 16 hex values each.
    /// </summary>
    /// <param name="bitmap">Image to convert.</param>
    /// <param name="name">Array name, written unchanged; must be valid according to <see cref="IsValidName"/>.</param>
    /// <param name="comment">Image title for the comment line, usually the file name.</param>
    /// <param name="newLine">Line terminator.</param>
    /// <exception cref="ArgumentException">The name is not usable as C identifier.</exception>
    public static string Format(MonoBitmap bitmap, string name, string comment, string newLine = "\r\n")
    {
        if (!IsValidName(name))
        {
            throw new ArgumentException($"'{name}' is not a valid array name.", nameof(name));
        }

        var sb = new StringBuilder(8 * 1024);
        sb.Append($"// '{comment}', {MonoBitmap.Width}x{MonoBitmap.Height}px").Append(newLine);
        sb.Append($"const unsigned char {name} [] PROGMEM = {{").Append(newLine);

        ReadOnlySpan<byte> data = bitmap.Data;
        for (int i = 0; i < data.Length; i++)
        {
            if (i % MonoBitmap.BytesPerRow == 0)
            {
                sb.Append('\t');
            }

            sb.Append("0x").Append(data[i].ToString("x2"));

            // image2cpp writes ", " after every value except the very last one.
            if (i < data.Length - 1)
            {
                sb.Append(", ");
            }

            if (i % MonoBitmap.BytesPerRow == MonoBitmap.BytesPerRow - 1)
            {
                sb.Append(newLine);
            }
        }

        return sb.Append("};").Append(newLine).ToString();
    }

    /// <summary>Creates the array blocks of several documents, one directly after the other.</summary>
    public static string FormatAll(IEnumerable<BitmapDocument> documents) =>
        string.Concat(documents.Select(d => Format(d.Bitmap, d.Name, d.Title)));

    /// <summary>
    /// Returns true if the name can be used as a C identifier: only ASCII letters, digits and
    /// underscores, no digit at the start and no keyword.
    /// </summary>
    public static bool IsValidName(string name) =>
        name.Length > 0 &&
        !char.IsAsciiDigit(name[0]) &&
        name.All(c => char.IsAsciiLetterOrDigit(c) || c == '_') &&
        !Keywords.Contains(name);

    /// <summary>
    /// Derives an array name from a file name. Only characters that C does not allow are replaced,
    /// e.g. "idle-blink-2" becomes "idle_blink_2". Nothing is added, so the result can still be
    /// invalid, for example because of a digit at the start.
    /// </summary>
    public static string ToArrayName(string fileName) =>
        string.Concat(fileName.Select(c => char.IsAsciiLetterOrDigit(c) ? c : '_'));
}
