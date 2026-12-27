namespace BitmapConverter.Core;

/// <summary>
/// One entry of the image list: the image with its name and undo history,
/// or a file that could not be loaded together with the reason.
/// </summary>
public sealed class BitmapDocument
{
    /// <summary>Earlier states, the most recent one on top.</summary>
    private readonly Stack<MonoBitmap> _undo = new();

    /// <summary>Undone states, the most recently undone one on top.</summary>
    private readonly Stack<MonoBitmap> _redo = new();

    /// <summary>State last loaded or saved; reference for <see cref="IsModified"/>.</summary>
    private MonoBitmap _saved;

    /// <summary>Name last loaded or saved, or null if the entry was never stored in any file.</summary>
    private string? _savedName;

    /// <summary>Source of <see cref="LoadError"/>, or null for a valid image.</summary>
    private readonly Func<string>? _loadError;

    /// <summary>Creates an entry for a valid image.</summary>
    /// <param name="name">Array name.</param>
    /// <param name="title">Image title for the comment line of the array block.</param>
    /// <param name="bitmap">The image.</param>
    /// <param name="isStored">False if the image does not exist in any file yet, e.g. a copy.</param>
    public BitmapDocument(string name, string title, MonoBitmap bitmap, bool isStored = true)
    {
        Name = name;
        Title = title;
        Bitmap = _saved = bitmap;
        _savedName = isStored ? name : null;
    }

    /// <summary>Creates an entry for an image that could not be loaded.</summary>
    /// <param name="name">Name shown in the list.</param>
    /// <param name="loadError">Returns the reason in the current language.</param>
    public BitmapDocument(string name, Func<string> loadError)
        : this(name, name, MonoBitmap.Empty)
    {
        _loadError = loadError;
    }

    /// <summary>Array name. May be invalid while the user is typing.</summary>
    public string Name { get; set; }

    /// <summary>Image title for the comment line of the array block.</summary>
    public string Title { get; }

    /// <summary>Current image; empty if the document could not be loaded.</summary>
    public MonoBitmap Bitmap { get; private set; }

    /// <summary>
    /// Reason why the image could not be loaded, in the current language, or null for a valid image.
    /// </summary>
    public string? LoadError => _loadError?.Invoke();

    /// <summary>True if image or name differ from the state last loaded or saved.</summary>
    public bool IsModified => Name != _savedName || !Bitmap.ContentEquals(_saved);

    /// <summary>True if there is a change to undo.</summary>
    public bool CanUndo => _undo.Count > 0;

    /// <summary>True if there is an undone change to restore.</summary>
    public bool CanRedo => _redo.Count > 0;

    /// <summary>Replaces the image as one undo step. Does nothing if no pixel changed.</summary>
    public void Apply(MonoBitmap bitmap)
    {
        if (LoadError is not null || bitmap.ContentEquals(Bitmap))
        {
            return;
        }

        _undo.Push(Bitmap);
        _redo.Clear();
        Bitmap = bitmap;
    }

    /// <summary>Reverts the last change, if any.</summary>
    public void Undo() => Step(_undo, _redo);

    /// <summary>Restores the last undone change, if any.</summary>
    public void Redo() => Step(_redo, _undo);

    /// <summary>Marks the current image and name as saved.</summary>
    public void MarkSaved()
    {
        _saved = Bitmap;
        _savedName = Name;
    }

    /// <summary>Takes the next state from one history and stores the current one in the other.</summary>
    private void Step(Stack<MonoBitmap> from, Stack<MonoBitmap> to)
    {
        if (from.TryPop(out MonoBitmap? bitmap))
        {
            to.Push(Bitmap);
            Bitmap = bitmap;
        }
    }
}
