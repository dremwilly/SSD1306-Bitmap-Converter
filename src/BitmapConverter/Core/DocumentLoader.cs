using System.Globalization;

namespace BitmapConverter.Core;

/// <summary>Loads BMP files, C sources and folders into image list entries.</summary>
public static class DocumentLoader
{
    /// <summary>Sorts "walk_2" before "walk_10".</summary>
    private static readonly StringComparer NaturalOrder = StringComparer.Create(
        CultureInfo.InvariantCulture, CompareOptions.NumericOrdering | CompareOptions.IgnoreCase);

    /// <summary>
    /// Loads all given paths. Folders are replaced by the BMP files directly inside them.
    /// Files are sorted by name; arrays of a C source keep their order.
    /// Unusable files never throw but result in an entry with a load error.
    /// </summary>
    public static IReadOnlyList<BitmapDocument> Load(IEnumerable<string> paths)
    {
        var documents = new List<BitmapDocument>();
        foreach (string path in Sort(paths))
        {
            try
            {
                if (Directory.Exists(path))
                {
                    documents.AddRange(Sort(Directory.GetFiles(path, "*.bmp")).SelectMany(LoadFile));
                }
                else
                {
                    documents.AddRange(LoadFile(path));
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                documents.Add(new BitmapDocument(Path.GetFileName(path), () => ex.Message));
            }
        }

        return documents;
    }

    /// <summary>Sorts without the extension, so that "walk.bmp" comes before "walk_1.bmp".</summary>
    private static IEnumerable<string> Sort(IEnumerable<string> paths) =>
        paths.OrderBy(p => Path.ChangeExtension(p, null), NaturalOrder);

    /// <summary>
    /// Loads a single file. The extension decides whether it is read as C source or as BMP.
    /// </summary>
    private static IReadOnlyList<BitmapDocument> LoadFile(string path)
    {
        try
        {
            return Path.GetExtension(path).ToLowerInvariant() is ".h" or ".hpp" or ".c" or ".cpp" or ".ino" or ".txt"
                ? LoadSource(path)
                : [LoadBmp(path)];
        }
        catch (BitmapFormatException ex)
        {
            return [new BitmapDocument(Path.GetFileName(path), ex.Reason)];
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return [new BitmapDocument(Path.GetFileName(path), () => ex.Message)];
        }
    }

    /// <summary>Loads a BMP file; its file name becomes title and array name.</summary>
    private static BitmapDocument LoadBmp(string path)
    {
        string title = Path.GetFileNameWithoutExtension(path);
        return new BitmapDocument(CArrayFormatter.ToArrayName(title), title, BmpReader.Read(File.ReadAllBytes(path)));
    }

    /// <summary>Loads all arrays of a C source file.</summary>
    private static IReadOnlyList<BitmapDocument> LoadSource(string path)
    {
        IReadOnlyList<ParsedArray> arrays = CArrayParser.Parse(File.ReadAllText(path));
        if (arrays.Count == 0)
        {
            throw new BitmapFormatException(() => Texts.NoArraysFound);
        }

        return [.. arrays.Select(a => a.Bitmap is null
            ? new BitmapDocument(a.Name, a.Error!)
            : new BitmapDocument(a.Name, a.Title, a.Bitmap))];
    }
}
