using System.Text.RegularExpressions;

namespace BitmapConverter.Core;

/// <summary>The image list in export order, including the checks across all entries.</summary>
public sealed partial class DocumentList
{
    /// <summary>Backing list of <see cref="Items"/>.</summary>
    private readonly List<BitmapDocument> _items = [];

    /// <summary>Splits a frame name such as "walk_2" into base name and frame number.</summary>
    [GeneratedRegex(@"^(?<base>.+)_(?<number>\d{1,6})$")]
    private static partial Regex FrameNameRegex();

    /// <summary>All entries in display and export order.</summary>
    public IReadOnlyList<BitmapDocument> Items => _items;

    /// <summary>Appends entries.</summary>
    public void AddRange(IEnumerable<BitmapDocument> documents) => _items.AddRange(documents);

    /// <summary>Removes an entry.</summary>
    public void Remove(BitmapDocument document) => _items.Remove(document);

    /// <summary>Removes all entries.</summary>
    public void Clear() => _items.Clear();

    /// <summary>
    /// Appends an empty image with an unused name. It counts as modified only after the first
    /// change, because nothing is lost before.
    /// </summary>
    public BitmapDocument AddNew()
    {
        string name = Texts.NewImageName;
        if (IsNameUsed(name))
        {
            name = GetNextFrameName(name);
        }

        var document = new BitmapDocument(name, name, MonoBitmap.Empty);
        _items.Add(document);
        return document;
    }

    /// <summary>
    /// Inserts a copy behind the original, named as the next free animation frame:
    /// "walk" becomes "walk_1", "walk_1" becomes "walk_2".
    /// </summary>
    public BitmapDocument Duplicate(BitmapDocument original)
    {
        string name = GetNextFrameName(original.Name);
        var copy = new BitmapDocument(name, name, original.Bitmap, isStored: false);
        _items.Insert(_items.IndexOf(original) + 1, copy);
        return copy;
    }

    /// <summary>
    /// Checks every entry and returns the reason why it cannot be exported, or null if it can.
    /// The result has the same order as <see cref="Items"/>.
    /// </summary>
    public IReadOnlyList<string?> GetProblems()
    {
        // C identifiers are case-sensitive, so the comparison is as well.
        HashSet<string> duplicates = _items
            .Where(d => d.LoadError is null)
            .GroupBy(d => d.Name, StringComparer.Ordinal)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToHashSet(StringComparer.Ordinal);

        return [.. _items.Select(d =>
            d.LoadError ??
            (!CArrayFormatter.IsValidName(d.Name) ? Texts.InvalidName :
             duplicates.Contains(d.Name) ? Texts.DuplicateName :
             null))];
    }

    /// <summary>Returns all entries without a problem.</summary>
    public IReadOnlyList<BitmapDocument> GetExportable() =>
        [.. _items.Zip(GetProblems()).Where(p => p.Second is null).Select(p => p.First)];

    /// <summary>Returns true if any entry already has this name.</summary>
    private bool IsNameUsed(string name) => _items.Any(d => d.Name == name);

    /// <summary>Returns the first unused frame name that follows the given name.</summary>
    private string GetNextFrameName(string name)
    {
        Match match = FrameNameRegex().Match(name);
        string baseName = match.Success ? match.Groups["base"].Value : name;
        int number = match.Success ? int.Parse(match.Groups["number"].Value) : 0;

        string candidate;
        do
        {
            candidate = $"{baseName}_{++number}";
        }
        while (IsNameUsed(candidate));

        return candidate;
    }
}
