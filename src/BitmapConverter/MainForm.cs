using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using BitmapConverter.Core;

namespace BitmapConverter;

/// <summary>
/// Main window: image list on the left, pixel editor and generated C code of the selected image
/// in the middle, drawing tools on the right. One image or all of them can be copied or saved as C array blocks.
/// </summary>
internal sealed partial class MainForm : Form
{
    /// <summary>All loaded images; the list view shows them in the same order.</summary>
    private readonly DocumentList _documents = new();

    /// <summary>Language and display color, kept in the roaming application data.</summary>
    private readonly UserSettings _settings = new(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BitmapConverter"));

    /// <summary>Selected image, or null if the list is empty or nothing is selected.</summary>
    private BitmapDocument? _current;

    /// <summary>True while the code itself changes the name field.</summary>
    private bool _updatingName;

    /// <summary>Edge length of the tool symbols at a display scaling of 100 %.</summary>
    private const int ToolIconSize = 24;

    /// <summary>Drawing tool of each tool button.</summary>
    private readonly Dictionary<RadioButton, EditorTool> _tools;

    /// <summary>Pen size of each size button.</summary>
    private readonly Dictionary<RadioButton, int> _penSizes;

    /// <summary>Display variant of each color button.</summary>
    private readonly Dictionary<RadioButton, DisplayColor> _displayColors;

    /// <summary>Creates the window with an empty image list.</summary>
    public MainForm()
    {
        InitializeComponent();
        Icon = AppIcon.Load();
        Text = $"Bitmap Converter {AppInfo.Version} (SSD1306, 128 x 64)";

        _tools = new Dictionary<RadioButton, EditorTool>
        {
            [penButton] = EditorTool.Pen,
            [eraserButton] = EditorTool.Eraser,
            [lineButton] = EditorTool.Line,
            [rectangleButton] = EditorTool.Rectangle,
            [circleButton] = EditorTool.Circle,
            [fillButton] = EditorTool.Fill,
        };
        _penSizes = new Dictionary<RadioButton, int>
        {
            [size1Button] = 1,
            [size2Button] = 2,
            [size3Button] = 3,
        };
        _displayColors = new Dictionary<RadioButton, DisplayColor>
        {
            [whiteButton] = DisplayColor.White,
            [blueButton] = DisplayColor.Blue,
            [yellowButton] = DisplayColor.Yellow,
            [yellowBlueButton] = DisplayColor.YellowBlue,
        };

        LoadToolIcons();

        DisplayColor color = _settings.DisplayColor.Load() ?? DisplayColor.White;
        _displayColors.Single(c => c.Value == color).Key.Checked = true;

        Texts.Language = _settings.Language.Load() ?? Texts.Language;
        ApplyLanguage();
    }

    #region Language

    /// <summary>Switches the user interface to another language and remembers it.</summary>
    private void SelectLanguage(Language language)
    {
        Texts.Language = language;
        _settings.Language.Save(language);
        ApplyLanguage();
    }

    /// <summary>
    /// Sets all texts of the window in the current language. This replaces the German texts of the
    /// designer file, which are only there to make the window readable in the designer.
    /// </summary>
    private void ApplyLanguage()
    {
        germanMenuItem.Checked = Texts.Language == Language.German;
        englishMenuItem.Checked = Texts.Language == Language.English;

        fileMenu.Text = Texts.FileMenu;
        SetMenuItem(newMenuItem, Texts.New, "Ctrl+N");
        SetMenuItem(openMenuItem, Texts.Open, "Ctrl+O");
        SetMenuItem(openFolderMenuItem, Texts.OpenFolder, "Ctrl+Shift+O");
        SetMenuItem(saveMenuItem, Texts.SaveCode, "Ctrl+S");
        SetMenuItem(saveAllMenuItem, Texts.SaveAllCode, "Ctrl+Shift+S");
        saveBmpMenuItem.Text = Texts.SaveBmp;
        SetMenuItem(closeProjectMenuItem, Texts.CloseProject, "Ctrl+W");
        exitMenuItem.Text = Texts.Exit;

        editMenu.Text = Texts.EditMenu;
        SetMenuItem(undoMenuItem, Texts.UndoMenu, "Ctrl+Z");
        SetMenuItem(redoMenuItem, Texts.RedoMenu, "Ctrl+Y");
        SetMenuItem(copyMenuItem, Texts.CopyCode, "Ctrl+Shift+C");
        SetMenuItem(copyAllMenuItem, Texts.CopyAllCode, "Ctrl+Shift+A");
        SetMenuItem(duplicateMenuItem, Texts.Duplicate, "Ctrl+D");
        SetMenuItem(removeMenuItem, Texts.Remove, "Del");

        languageMenu.Text = Texts.LanguageMenu;
        helpMenu.Text = Texts.HelpMenu;
        aboutMenuItem.Text = Texts.About;

        nameLabel.Text = Texts.Name;
        SetMenuItem(copySelectionMenuItem, Texts.Copy, "Ctrl+C");
        SetMenuItem(selectAllMenuItem, Texts.SelectAll, "Ctrl+A");

        toolsLabel.Text = Texts.ToolsSection;
        SetButton(penButton, Texts.Pen, Texts.PenTip);
        SetButton(eraserButton, Texts.Eraser, Texts.EraserTip);
        SetButton(lineButton, Texts.Line, Texts.LineTip);
        SetButton(rectangleButton, Texts.Rectangle, Texts.RectangleTip);
        SetButton(circleButton, Texts.Circle, Texts.CircleTip);
        SetButton(fillButton, Texts.Fill, Texts.FillTip);

        sizeLabel.Text = Texts.SizeSection;
        foreach ((RadioButton button, int size) in _penSizes)
        {
            SetButton(button, Texts.PenSize(size), Texts.SizeTip);
        }

        imageLabel.Text = Texts.ImageSection;
        SetButton(undoButton, Texts.Undo, Texts.UndoTip);
        SetButton(redoButton, Texts.Redo, Texts.RedoTip);
        SetButton(gridButton, Texts.Grid, Texts.GridTip);
        SetButton(invertButton, Texts.Invert, Texts.InvertTip);
        SetButton(clearButton, Texts.Clear, Texts.ClearTip);

        moveLabel.Text = Texts.MoveSection;
        SetButton(leftButton, Texts.MoveLeft, Texts.MoveLeftTip);
        SetButton(rightButton, Texts.MoveRight, Texts.MoveRightTip);
        SetButton(upButton, Texts.MoveUp, Texts.MoveUpTip);
        SetButton(downButton, Texts.MoveDown, Texts.MoveDownTip);

        previewLabel.Text = Texts.PreviewSection;
        SetButton(whiteButton, Texts.ColorWhite, Texts.ColorTip);
        SetButton(blueButton, Texts.ColorBlue, Texts.ColorTip);
        SetButton(yellowButton, Texts.ColorYellow, Texts.ColorTip);
        SetButton(yellowBlueButton, Texts.ColorYellowBlue, Texts.ColorYellowBlueTip);

        openFileDialog.Filter = Texts.OpenFilter;
        saveCodeDialog.Filter = Texts.CodeFilter;
        folderBrowserDialog.Description = Texts.FolderDescription;

        // Refreshes the list and the status bar.
        UpdateView();

        static void SetMenuItem(ToolStripMenuItem item, string text, string shortcut)
        {
            item.Text = text;
            item.ShortcutKeyDisplayString = Texts.Shortcut(shortcut);
        }

        // The buttons only show a symbol, so the name goes to the tooltip and to screen readers.
        void SetButton(ButtonBase button, string text, string description)
        {
            button.AccessibleName = text;
            toolTip.SetToolTip(button, $"{text}\n{description}");
        }
    }

    /// <summary>Switches to German.</summary>
    private void GermanMenuItem_Click(object? sender, EventArgs e) => SelectLanguage(Language.German);

    /// <summary>Switches to English.</summary>
    private void EnglishMenuItem_Click(object? sender, EventArgs e) => SelectLanguage(Language.English);

    #endregion

    #region List

    /// <summary>
    /// Loads files and folders, appends them to the list and selects the first valid image.
    /// </summary>
    private void AddFiles(IEnumerable<string> paths)
    {
        IReadOnlyList<BitmapDocument> loaded = DocumentLoader.Load(paths);
        if (loaded.Count == 0)
        {
            ShowError(Texts.NoBitmapsFound);
            return;
        }

        _documents.AddRange(loaded);
        RebuildList(loaded.FirstOrDefault(d => d.LoadError is null) ?? loaded[0]);
    }

    /// <summary>Recreates all list rows after entries were added or removed.</summary>
    private void RebuildList(BitmapDocument? select)
    {
        documentListView.BeginUpdate();
        documentListView.Items.Clear();
        foreach (BitmapDocument document in _documents.Items)
        {
            var item = new ListViewItem([document.Name, string.Empty]) { Tag = document };
            documentListView.Items.Add(item);
            if (document == select)
            {
                item.Selected = true;
                item.Focused = true;
            }
        }

        documentListView.EndUpdate();
        documentListView.FocusedItem?.EnsureVisible();
        SelectDocument(select);
    }

    /// <summary>Makes an image the current one and shows it. Null clears the view.</summary>
    private void SelectDocument(BitmapDocument? document)
    {
        _current = document;
        _updatingName = true;
        nameTextBox.Text = document?.Name ?? string.Empty;
        _updatingName = false;
        UpdateView();
    }

    /// <summary>Updates list texts, editor, code and command states from the documents.</summary>
    private void UpdateView()
    {
        IReadOnlyList<string?> problems = _documents.GetProblems();
        string? currentProblem = null;
        int exportable = 0;

        for (int i = 0; i < documentListView.Items.Count; i++)
        {
            BitmapDocument document = _documents.Items[i];
            ListViewItem item = documentListView.Items[i];
            SetText(item.SubItems[0], document.Name);
            SetText(item.SubItems[1], problems[i] ?? (document.IsModified ? Texts.Modified : "OK"));
            item.ToolTipText = problems[i] ?? string.Empty;
            item.ForeColor = problems[i] is null ? SystemColors.WindowText : Color.Firebrick;

            exportable += problems[i] is null ? 1 : 0;
            if (document == _current)
            {
                currentProblem = problems[i];
            }
        }

        bool editable = _current is { LoadError: null };
        bool ready = editable && CArrayFormatter.IsValidName(_current!.Name);

        editor.Bitmap = editable ? _current!.Bitmap : null;
        codeTextBox.Text = ready
            ? CArrayFormatter.Format(_current!.Bitmap, _current.Name, _current.Title)
            : string.Empty;

        nameTextBox.Enabled = editable;
        toolPanel.Enabled = editable;
        undoButton.Enabled = undoMenuItem.Enabled = editable && _current!.CanUndo;
        redoButton.Enabled = redoMenuItem.Enabled = editable && _current!.CanRedo;
        duplicateMenuItem.Enabled = editable;
        removeMenuItem.Enabled = documentListView.SelectedItems.Count > 0;
        copyMenuItem.Enabled = ready;
        saveMenuItem.Enabled = ready;
        saveBmpMenuItem.Enabled = editable;
        copyAllMenuItem.Enabled = exportable > 0;
        saveAllMenuItem.Enabled = exportable > 0;
        closeProjectMenuItem.Enabled = _documents.Items.Count > 0;

        int total = _documents.Items.Count;
        statusLabel.Text =
            total == 0 ? Texts.EmptyListHint :
            currentProblem is not null ? currentProblem :
            exportable < total ? Texts.Exportable(exportable, total) :
            Texts.Images(total);

        // Assigning an unchanged text would still repaint the row and make the list flicker.
        static void SetText(ListViewItem.ListViewSubItem subItem, string text)
        {
            if (subItem.Text != text)
            {
                subItem.Text = text;
            }
        }
    }

    /// <summary>Shows the image that was selected in the list.</summary>
    private void DocumentListView_SelectedIndexChanged(object? sender, EventArgs e)
    {
        // Changing the selection raises this event with an empty selection first.
        // Keeping the current image until the new one is known avoids flicker.
        if (documentListView.SelectedItems.Count > 0)
        {
            var document = (BitmapDocument)documentListView.SelectedItems[0].Tag!;
            if (document != _current)
            {
                SelectDocument(document);
            }
        }
    }

    /// <summary>Handles Del (remove) and Ctrl+A (select all) in the list.</summary>
    private void DocumentListView_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Delete)
        {
            RemoveSelected();
        }
        else if (e.KeyData == (Keys.Control | Keys.A))
        {
            foreach (ListViewItem item in documentListView.Items)
            {
                item.Selected = true;
            }
        }
    }

    /// <summary>Removes all selected images, after confirmation if changes would be lost.</summary>
    private void RemoveSelected()
    {
        List<BitmapDocument> selected =
            [.. documentListView.SelectedItems.Cast<ListViewItem>().Select(i => (BitmapDocument)i.Tag!)];
        if (selected.Count == 0 || !ConfirmUnsavedChanges(selected))
        {
            return;
        }

        int index = documentListView.SelectedIndices[0];
        selected.ForEach(_documents.Remove);

        int count = _documents.Items.Count;
        RebuildList(count == 0 ? null : _documents.Items[Math.Min(index, count - 1)]);
    }

    /// <summary>Closes all images and continues with an empty list, like after the start.</summary>
    private void CloseProject()
    {
        if (ConfirmUnsavedChanges(_documents.Items))
        {
            _documents.Clear();
            RebuildList(null);
        }
    }

    /// <summary>
    /// Offers to save, discard or cancel if any of the given images has unsaved changes.
    /// </summary>
    /// <param name="documents">Images that are about to be closed.</param>
    /// <returns>True if the images may be closed.</returns>
    private bool ConfirmUnsavedChanges(IReadOnlyList<BitmapDocument> documents)
    {
        int modified = documents.Count(d => d.IsModified);
        if (modified == 0)
        {
            return true;
        }

        var save = new TaskDialogButton(Texts.SaveButton);
        var discard = new TaskDialogButton(Texts.DiscardButton);
        TaskDialogButton answer = Ask(Texts.SaveChanges, Texts.UnsavedChanges(modified), save, discard);
        return answer == discard || (answer == save && SaveChanges(documents));
    }

    /// <summary>
    /// Saves the given images to one C file. Unmodified images are included, so that a previously
    /// saved file can be replaced by a complete one.
    /// </summary>
    /// <returns>True if no unsaved changes are left; false if the user canceled or saving failed.</returns>
    private bool SaveChanges(IReadOnlyList<BitmapDocument> documents)
    {
        // Entries with an invalid name would be left out and their changes silently lost.
        IReadOnlyList<string?> problems = _documents.GetProblems();
        for (int i = 0; i < problems.Count; i++)
        {
            BitmapDocument document = _documents.Items[i];
            if (problems[i] is { } problem && document.IsModified && documents.Contains(document))
            {
                ShowError(Texts.CannotSaveChanges(document.Name, problem));
                return false;
            }
        }

        SaveBlocks([.. _documents.GetExportable().Where(documents.Contains)], "bitmaps");
        return !documents.Any(d => d.IsModified);
    }

    #endregion

    #region Editing

    /// <summary>Applies an operation to the selected image as one undo step.</summary>
    private void Edit(Func<MonoBitmap, MonoBitmap> operation)
    {
        if (_current is { LoadError: null } && !editor.IsDrawing)
        {
            _current.Apply(operation(_current.Bitmap));
            UpdateView();
        }
    }

    /// <summary>Reverts the last change of the current image.</summary>
    private void Undo()
    {
        if (!editor.IsDrawing)
        {
            _current?.Undo();
            UpdateView();
        }
    }

    /// <summary>Restores the last undone change of the current image.</summary>
    private void Redo()
    {
        if (!editor.IsDrawing)
        {
            _current?.Redo();
            UpdateView();
        }
    }

    /// <summary>Loads the symbols of the tool panel in the size for the current display scaling.</summary>
    private void LoadToolIcons()
    {
        var icons = new Dictionary<ButtonBase, string>
        {
            [penButton] = "pen",
            [eraserButton] = "eraser",
            [lineButton] = "line",
            [rectangleButton] = "rectangle",
            [circleButton] = "circle",
            [fillButton] = "fill",
            [size1Button] = "size1",
            [size2Button] = "size2",
            [size3Button] = "size3",
            [undoButton] = "undo",
            [redoButton] = "redo",
            [gridButton] = "grid",
            [invertButton] = "invert",
            [clearButton] = "clear",
            [leftButton] = "left",
            [rightButton] = "right",
            [upButton] = "up",
            [downButton] = "down",
            [whiteButton] = "color_white",
            [blueButton] = "color_blue",
            [yellowButton] = "color_yellow",
            [yellowBlueButton] = "color_yellow_blue",
        };

        foreach ((ButtonBase button, string name) in icons)
        {
            Image? previous = button.Image;
            button.Image = ToolIcons.Load(name, LogicalToDeviceUnits(ToolIconSize));
            previous?.Dispose();
        }
    }

    /// <summary>Reloads the symbols when the window moves to a display with another scaling.</summary>
    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        base.OnDpiChanged(e);
        LoadToolIcons();
    }

    /// <summary>Activates the drawing tool of the button that was selected.</summary>
    private void ToolButton_CheckedChanged(object? sender, EventArgs e)
    {
        if (sender is RadioButton { Checked: true } button)
        {
            editor.Tool = _tools[button];
        }
    }

    /// <summary>Sets the pen size of the button that was selected.</summary>
    private void SizeButton_CheckedChanged(object? sender, EventArgs e)
    {
        if (sender is RadioButton { Checked: true } button)
        {
            editor.PenSize = _penSizes[button];
        }
    }

    /// <summary>Shows the preview in the color of the button that was selected and remembers it.</summary>
    private void ColorButton_CheckedChanged(object? sender, EventArgs e)
    {
        if (sender is RadioButton { Checked: true } button)
        {
            displayPhoto.Color = _displayColors[button];
            _settings.DisplayColor.Save(displayPhoto.Color);
        }
    }

    /// <summary>Stores a finished stroke in the current image as one undo step.</summary>
    private void Editor_StrokeCompleted(object? sender, EventArgs e)
    {
        _current?.Apply(editor.Bitmap!);
        UpdateView();
    }

    /// <summary>Keeps the display preview up to date, even in the middle of a stroke.</summary>
    private void Editor_BitmapChanged(object? sender, EventArgs e) => displayPhoto.Bitmap = editor.Bitmap;

    /// <summary>
    /// Gives the focus to the editor after a divider was dragged. Otherwise the divider would keep
    /// it and show a dotted focus pattern. Delayed, because the drag is not finished yet.
    /// </summary>
    private void SplitContainer_MouseUp(object? sender, MouseEventArgs e) => BeginInvoke(() => editor.Focus());

    /// <summary>Shows the pixel position below the mouse in the status bar.</summary>
    private void Editor_PixelHovered(object? sender, Point? pixel) =>
        positionLabel.Text = pixel is { } p ? $"X {p.X}, Y {p.Y}" : string.Empty;

    /// <summary>Renames the current image while the user is typing.</summary>
    private void NameTextBox_TextChanged(object? sender, EventArgs e)
    {
        if (!_updatingName && _current is not null)
        {
            _current.Name = nameTextBox.Text;
            UpdateView();
        }
    }

    /// <summary>Tool panel: undo.</summary>
    private void UndoButton_Click(object? sender, EventArgs e) => Undo();

    /// <summary>Tool panel: redo.</summary>
    private void RedoButton_Click(object? sender, EventArgs e) => Redo();

    /// <summary>Menu: undo.</summary>
    private void UndoMenuItem_Click(object? sender, EventArgs e) => Undo();

    /// <summary>Menu: redo.</summary>
    private void RedoMenuItem_Click(object? sender, EventArgs e) => Redo();

    /// <summary>Toggles all pixels.</summary>
    private void InvertButton_Click(object? sender, EventArgs e) => Edit(b => b.Invert());

    /// <summary>Switches all pixels off.</summary>
    private void ClearButton_Click(object? sender, EventArgs e) => Edit(_ => MonoBitmap.Empty);

    /// <summary>Moves the image one pixel to the left.</summary>
    private void LeftButton_Click(object? sender, EventArgs e) => Edit(b => BitmapOperations.Shift(b, -1, 0));

    /// <summary>Moves the image one pixel to the right.</summary>
    private void RightButton_Click(object? sender, EventArgs e) => Edit(b => BitmapOperations.Shift(b, 1, 0));

    /// <summary>Moves the image one pixel up.</summary>
    private void UpButton_Click(object? sender, EventArgs e) => Edit(b => BitmapOperations.Shift(b, 0, -1));

    /// <summary>Moves the image one pixel down.</summary>
    private void DownButton_Click(object? sender, EventArgs e) => Edit(b => BitmapOperations.Shift(b, 0, 1));

    /// <summary>Shows or hides the pixel grid.</summary>
    private void GridButton_CheckedChanged(object? sender, EventArgs e) => editor.ShowGrid = gridButton.Checked;

    #endregion

    #region Files and clipboard

    /// <summary>Opens one or more BMP or C files.</summary>
    private void OpenMenuItem_Click(object? sender, EventArgs e)
    {
        if (openFileDialog.ShowDialog(this) == DialogResult.OK)
        {
            AddFiles(openFileDialog.FileNames);
        }
    }

    /// <summary>Opens all BMP files of a folder.</summary>
    private void OpenFolderMenuItem_Click(object? sender, EventArgs e)
    {
        if (folderBrowserDialog.ShowDialog(this) == DialogResult.OK)
        {
            AddFiles([folderBrowserDialog.SelectedPath]);
        }
    }

    /// <summary>Adds an empty image and selects it.</summary>
    private void NewMenuItem_Click(object? sender, EventArgs e) => RebuildList(_documents.AddNew());

    /// <summary>Adds a copy of the current image as the next animation frame and selects it.</summary>
    private void DuplicateMenuItem_Click(object? sender, EventArgs e)
    {
        if (_current is { LoadError: null })
        {
            RebuildList(_documents.Duplicate(_current));
        }
    }

    /// <summary>Removes the selected images from the list.</summary>
    private void RemoveMenuItem_Click(object? sender, EventArgs e) => RemoveSelected();

    /// <summary>Copies the array block of the current image.</summary>
    private void CopyMenuItem_Click(object? sender, EventArgs e) => CopyBlocks([_current!]);

    /// <summary>Copies the array blocks of all exportable images.</summary>
    private void CopyAllMenuItem_Click(object? sender, EventArgs e) => CopyBlocks(_documents.GetExportable());

    /// <summary>Saves the array block of the current image.</summary>
    private void SaveMenuItem_Click(object? sender, EventArgs e) =>
        SaveBlocks([_current!], _current!.Name);

    /// <summary>Saves the array blocks of all exportable images to one file.</summary>
    private void SaveAllMenuItem_Click(object? sender, EventArgs e) =>
        SaveBlocks(_documents.GetExportable(), "bitmaps");

    /// <summary>
    /// Prepares the context menu of the C code. It replaces the one of Windows, which also offers
    /// functions for right-to-left texts and Unicode control characters.
    /// </summary>
    private void CodeContextMenu_Opening(object? sender, CancelEventArgs e)
    {
        // The right mouse button does not set the focus, and without it a selection is not visible.
        // A text box may select its whole text when it gets the focus, so the selection is restored.
        if (!codeTextBox.Focused)
        {
            (int start, int length) = (codeTextBox.SelectionStart, codeTextBox.SelectionLength);
            codeTextBox.Focus();
            codeTextBox.Select(start, length);
        }

        copySelectionMenuItem.Enabled = codeTextBox.SelectionLength > 0;
        selectAllMenuItem.Enabled = codeTextBox.TextLength > 0;
    }

    /// <summary>Context menu: copies the selected part of the C code.</summary>
    private void CopySelectionMenuItem_Click(object? sender, EventArgs e) => codeTextBox.Copy();

    /// <summary>Context menu: selects the whole C code.</summary>
    private void SelectAllMenuItem_Click(object? sender, EventArgs e) => codeTextBox.SelectAll();

    /// <summary>Copies the array blocks of all given images to the clipboard.</summary>
    private void CopyBlocks(IReadOnlyList<BitmapDocument> documents)
    {
        try
        {
            Clipboard.SetText(CArrayFormatter.FormatAll(documents));
            statusLabel.Text = Texts.Copied(documents.Count);
        }
        catch (ExternalException ex)
        {
            // Another process may keep the clipboard locked.
            ShowError(ex.Message);
        }
    }

    /// <summary>Saves the array blocks of all given images to one file chosen by the user.</summary>
    private void SaveBlocks(IReadOnlyList<BitmapDocument> documents, string defaultName)
    {
        saveCodeDialog.FileName = defaultName;
        if (saveCodeDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        string path = saveCodeDialog.FileName;
        TrySave(documents, path, () =>
        {
            // The dialog already asked about overwriting, but a hand-written header can also
            // contain macros that would be lost.
            if (File.Exists(path) && CArrayParser.ContainsOtherCode(File.ReadAllText(path)) &&
                !ConfirmReplace(path))
            {
                return false;
            }

            // UTF-8 without BOM, since some embedded toolchains stumble over a BOM.
            File.WriteAllText(path, CArrayFormatter.FormatAll(documents), new UTF8Encoding(false));
            return true;
        });
    }

    /// <summary>Saves the current image as a 1-bit BMP file.</summary>
    private void SaveBmpMenuItem_Click(object? sender, EventArgs e)
    {
        BitmapDocument document = _current!;
        saveBmpDialog.FileName = CArrayFormatter.ToArrayName(document.Name);
        if (saveBmpDialog.ShowDialog(this) == DialogResult.OK)
        {
            TrySave([document], saveBmpDialog.FileName, () =>
            {
                File.WriteAllBytes(saveBmpDialog.FileName, BmpWriter.Write(document.Bitmap));
                return true;
            });
        }
    }

    /// <summary>
    /// Runs a save action and marks the documents as saved. The action returns false if the
    /// user canceled it.
    /// </summary>
    private void TrySave(IReadOnlyList<BitmapDocument> documents, string path, Func<bool> save)
    {
        try
        {
            if (!save())
            {
                return;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowError(ex.Message);
            return;
        }

        foreach (BitmapDocument document in documents)
        {
            document.MarkSaved();
        }

        UpdateView();
        statusLabel.Text = Texts.Saved(documents.Count, path);
    }

    /// <summary>Closes all images without ending the program.</summary>
    private void CloseProjectMenuItem_Click(object? sender, EventArgs e) => CloseProject();

    /// <summary>Closes the window; unsaved changes are handled in <see cref="OnFormClosing"/>.</summary>
    private void ExitMenuItem_Click(object? sender, EventArgs e) => Close();

    /// <summary>Accepts files and folders dragged into the window.</summary>
    private void MainForm_DragEnter(object? sender, DragEventArgs e) =>
        e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true ? DragDropEffects.Copy : DragDropEffects.None;

    /// <summary>Loads the dropped files and folders.</summary>
    private void MainForm_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] paths)
        {
            AddFiles(paths);
        }
    }

    #endregion

    /// <summary>Shows the info box.</summary>
    private void AboutMenuItem_Click(object? sender, EventArgs e)
    {
        using var dialog = new AboutForm();
        dialog.ShowDialog(this);
    }

    /// <summary>
    /// Handles undo and redo. All other shortcuts are assigned to their menu items, which would
    /// not allow an exception for the name field.
    /// </summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        // A command in the middle of a stroke could switch to another image, which would then
        // receive the stroke.
        if (editor.IsDrawing)
        {
            return true;
        }

        switch (keyData)
        {
            // The name field has its own undo.
            case Keys.Control | Keys.Z when !nameTextBox.Focused:
                Undo();
                return true;
            case Keys.Control | Keys.Y when !nameTextBox.Focused:
                Redo();
                return true;
            default:
                return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    /// <summary>
    /// Asks before unsaved changes are lost. Only done when the user closes the window, so that
    /// the program does not block a shutdown of Windows.
    /// </summary>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing && !ConfirmUnsavedChanges(_documents.Items))
        {
            e.Cancel = true;
        }

        base.OnFormClosing(e);
    }

    /// <summary>Asks before other code in an existing file is lost.</summary>
    private bool ConfirmReplace(string path)
    {
        var replace = new TaskDialogButton(Texts.ReplaceButton);
        return Ask(Texts.ReplaceFile, Texts.ConfirmReplaceCode(Path.GetFileName(path)), replace) == replace;
    }

    /// <summary>
    /// Asks a question. "Cancel" is always added and is the default. In contrast to a message box,
    /// all buttons are in the language of the program.
    /// </summary>
    /// <returns>The clicked button; for Esc and "Cancel" none of the given ones.</returns>
    private TaskDialogButton Ask(string heading, string text, params TaskDialogButton[] choices)
    {
        var cancel = new TaskDialogButton(Texts.CancelButton);
        var page = new TaskDialogPage
        {
            Caption = Text,
            Heading = heading,
            Text = text,
            Icon = TaskDialogIcon.Warning,
            AllowCancel = true,
            DefaultButton = cancel,
        };
        foreach (TaskDialogButton button in choices)
        {
            page.Buttons.Add(button);
        }

        page.Buttons.Add(cancel);
        return TaskDialog.ShowDialog(this, page);
    }

    /// <summary>Shows an error message.</summary>
    private void ShowError(string message) =>
        MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
}
