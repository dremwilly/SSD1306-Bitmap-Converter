namespace BitmapConverter;

partial class MainForm
{
    /// <summary>Required designer variable.</summary>
    private System.ComponentModel.IContainer components = null!;

    /// <summary>Clean up any resources being used.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        menuStrip = new MenuStrip();
        fileMenu = new ToolStripMenuItem();
        newMenuItem = new ToolStripMenuItem();
        openMenuItem = new ToolStripMenuItem();
        openFolderMenuItem = new ToolStripMenuItem();
        fileSeparator1 = new ToolStripSeparator();
        saveMenuItem = new ToolStripMenuItem();
        saveAllMenuItem = new ToolStripMenuItem();
        saveBmpMenuItem = new ToolStripMenuItem();
        fileSeparator2 = new ToolStripSeparator();
        closeProjectMenuItem = new ToolStripMenuItem();
        exitMenuItem = new ToolStripMenuItem();
        editMenu = new ToolStripMenuItem();
        undoMenuItem = new ToolStripMenuItem();
        redoMenuItem = new ToolStripMenuItem();
        editMenuSeparator1 = new ToolStripSeparator();
        copyMenuItem = new ToolStripMenuItem();
        copyAllMenuItem = new ToolStripMenuItem();
        editMenuSeparator2 = new ToolStripSeparator();
        duplicateMenuItem = new ToolStripMenuItem();
        removeMenuItem = new ToolStripMenuItem();
        languageMenu = new ToolStripMenuItem();
        germanMenuItem = new ToolStripMenuItem();
        englishMenuItem = new ToolStripMenuItem();
        helpMenu = new ToolStripMenuItem();
        aboutMenuItem = new ToolStripMenuItem();
        splitContainer = new SplitContainer();
        documentListView = new ListView();
        nameColumn = new ColumnHeader();
        statusColumn = new ColumnHeader();
        layoutPanel = new TableLayoutPanel();
        namePanel = new FlowLayoutPanel();
        nameLabel = new Label();
        nameTextBox = new TextBox();
        toolPanel = new FlowLayoutPanel();
        toolsLabel = new Label();
        toolsPanel = new TableLayoutPanel();
        penButton = new RadioButton();
        eraserButton = new RadioButton();
        fillButton = new RadioButton();
        lineButton = new RadioButton();
        rectangleButton = new RadioButton();
        circleButton = new RadioButton();
        sizeLabel = new Label();
        sizePanel = new TableLayoutPanel();
        size1Button = new RadioButton();
        size2Button = new RadioButton();
        size3Button = new RadioButton();
        imageLabel = new Label();
        imagePanel = new TableLayoutPanel();
        undoButton = new Button();
        redoButton = new Button();
        gridButton = new CheckBox();
        invertButton = new Button();
        clearButton = new Button();
        moveLabel = new Label();
        movePanel = new TableLayoutPanel();
        leftButton = new Button();
        rightButton = new Button();
        upButton = new Button();
        downButton = new Button();
        previewLabel = new Label();
        colorPanel = new TableLayoutPanel();
        whiteButton = new RadioButton();
        blueButton = new RadioButton();
        yellowButton = new RadioButton();
        yellowBlueButton = new RadioButton();
        displayPhoto = new DisplayPhoto();
        toolTip = new ToolTip(components);
        editorSplitContainer = new SplitContainer();
        editor = new PixelEditor();
        codeContextMenu = new ContextMenuStrip(components);
        copySelectionMenuItem = new ToolStripMenuItem();
        selectAllMenuItem = new ToolStripMenuItem();
        codeTextBox = new TextBox();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        positionLabel = new ToolStripStatusLabel();
        openFileDialog = new OpenFileDialog();
        folderBrowserDialog = new FolderBrowserDialog();
        saveCodeDialog = new SaveFileDialog();
        saveBmpDialog = new SaveFileDialog();
        menuStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
        splitContainer.Panel1.SuspendLayout();
        splitContainer.Panel2.SuspendLayout();
        splitContainer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)editorSplitContainer).BeginInit();
        editorSplitContainer.Panel1.SuspendLayout();
        editorSplitContainer.Panel2.SuspendLayout();
        editorSplitContainer.SuspendLayout();
        layoutPanel.SuspendLayout();
        namePanel.SuspendLayout();
        toolPanel.SuspendLayout();
        toolsPanel.SuspendLayout();
        sizePanel.SuspendLayout();
        imagePanel.SuspendLayout();
        movePanel.SuspendLayout();
        colorPanel.SuspendLayout();
        codeContextMenu.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // menuStrip
        // 
        menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, editMenu, languageMenu, helpMenu });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(1240, 24);
        menuStrip.TabIndex = 0;
        // 
        // fileMenu
        // 
        fileMenu.DropDownItems.AddRange(new ToolStripItem[] { newMenuItem, openMenuItem, openFolderMenuItem, fileSeparator1, saveMenuItem, saveAllMenuItem, saveBmpMenuItem, fileSeparator2, closeProjectMenuItem, exitMenuItem });
        fileMenu.Name = "fileMenu";
        fileMenu.Text = "&Datei";
        // 
        // newMenuItem
        // 
        newMenuItem.Name = "newMenuItem";
        newMenuItem.ShortcutKeys = Keys.Control | Keys.N;
        newMenuItem.Text = "&Neu";
        newMenuItem.Click += NewMenuItem_Click;
        // 
        // openMenuItem
        // 
        openMenuItem.Name = "openMenuItem";
        openMenuItem.ShortcutKeys = Keys.Control | Keys.O;
        openMenuItem.Text = "Ö&ffnen...";
        openMenuItem.Click += OpenMenuItem_Click;
        // 
        // openFolderMenuItem
        // 
        openFolderMenuItem.Name = "openFolderMenuItem";
        openFolderMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.O;
        openFolderMenuItem.Text = "O&rdner öffnen...";
        openFolderMenuItem.Click += OpenFolderMenuItem_Click;
        // 
        // fileSeparator1
        // 
        fileSeparator1.Name = "fileSeparator1";
        // 
        // saveMenuItem
        // 
        saveMenuItem.Name = "saveMenuItem";
        saveMenuItem.ShortcutKeys = Keys.Control | Keys.S;
        saveMenuItem.Text = "C-Code &speichern...";
        saveMenuItem.Click += SaveMenuItem_Click;
        // 
        // saveAllMenuItem
        // 
        saveAllMenuItem.Name = "saveAllMenuItem";
        saveAllMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
        saveAllMenuItem.Text = "&Alle als C-Code speichern...";
        saveAllMenuItem.Click += SaveAllMenuItem_Click;
        // 
        // saveBmpMenuItem
        // 
        saveBmpMenuItem.Name = "saveBmpMenuItem";
        saveBmpMenuItem.Text = "Als &BMP speichern...";
        saveBmpMenuItem.Click += SaveBmpMenuItem_Click;
        // 
        // fileSeparator2
        // 
        fileSeparator2.Name = "fileSeparator2";
        // 
        // closeProjectMenuItem
        // 
        closeProjectMenuItem.Name = "closeProjectMenuItem";
        closeProjectMenuItem.ShortcutKeys = Keys.Control | Keys.W;
        closeProjectMenuItem.Text = "Projekt sch&ließen";
        closeProjectMenuItem.Click += CloseProjectMenuItem_Click;
        // 
        // exitMenuItem
        // 
        exitMenuItem.Name = "exitMenuItem";
        exitMenuItem.ShortcutKeyDisplayString = "Alt+F4";
        exitMenuItem.Text = "B&eenden";
        exitMenuItem.Click += ExitMenuItem_Click;
        // 
        // editMenu
        // 
        editMenu.DropDownItems.AddRange(new ToolStripItem[] { undoMenuItem, redoMenuItem, editMenuSeparator1, copyMenuItem, copyAllMenuItem, editMenuSeparator2, duplicateMenuItem, removeMenuItem });
        editMenu.Name = "editMenu";
        editMenu.Text = "&Bearbeiten";
        // 
        // undoMenuItem
        // 
        undoMenuItem.Name = "undoMenuItem";
        undoMenuItem.ShortcutKeyDisplayString = "Strg+Z";
        undoMenuItem.Text = "&Rückgängig";
        undoMenuItem.Click += UndoMenuItem_Click;
        // 
        // redoMenuItem
        // 
        redoMenuItem.Name = "redoMenuItem";
        redoMenuItem.ShortcutKeyDisplayString = "Strg+Y";
        redoMenuItem.Text = "&Wiederholen";
        redoMenuItem.Click += RedoMenuItem_Click;
        // 
        // editMenuSeparator1
        // 
        editMenuSeparator1.Name = "editMenuSeparator1";
        // 
        // copyMenuItem
        // 
        copyMenuItem.Name = "copyMenuItem";
        copyMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.C;
        copyMenuItem.Text = "C-Code &kopieren";
        copyMenuItem.Click += CopyMenuItem_Click;
        // 
        // copyAllMenuItem
        // 
        copyAllMenuItem.Name = "copyAllMenuItem";
        copyAllMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.A;
        copyAllMenuItem.Text = "&Alle als C-Code kopieren";
        copyAllMenuItem.Click += CopyAllMenuItem_Click;
        // 
        // editMenuSeparator2
        // 
        editMenuSeparator2.Name = "editMenuSeparator2";
        // 
        // duplicateMenuItem
        // 
        duplicateMenuItem.Name = "duplicateMenuItem";
        duplicateMenuItem.ShortcutKeys = Keys.Control | Keys.D;
        duplicateMenuItem.Text = "Bild &duplizieren";
        duplicateMenuItem.Click += DuplicateMenuItem_Click;
        // 
        // removeMenuItem
        // 
        removeMenuItem.Name = "removeMenuItem";
        removeMenuItem.ShortcutKeyDisplayString = "Entf";
        removeMenuItem.Text = "Bild &entfernen";
        removeMenuItem.Click += RemoveMenuItem_Click;
        // 
        // languageMenu
        // 
        languageMenu.DropDownItems.AddRange(new ToolStripItem[] { germanMenuItem, englishMenuItem });
        languageMenu.Name = "languageMenu";
        languageMenu.Text = "&Sprache";
        // 
        // germanMenuItem
        // 
        germanMenuItem.Name = "germanMenuItem";
        germanMenuItem.Text = "&Deutsch";
        germanMenuItem.Click += GermanMenuItem_Click;
        // 
        // englishMenuItem
        // 
        englishMenuItem.Name = "englishMenuItem";
        englishMenuItem.Text = "&English";
        englishMenuItem.Click += EnglishMenuItem_Click;
        // 
        // helpMenu
        // 
        helpMenu.DropDownItems.AddRange(new ToolStripItem[] { aboutMenuItem });
        helpMenu.Name = "helpMenu";
        helpMenu.Text = "&Hilfe";
        // 
        // aboutMenuItem
        // 
        aboutMenuItem.Name = "aboutMenuItem";
        aboutMenuItem.Text = "&Info...";
        aboutMenuItem.Click += AboutMenuItem_Click;
        // 
        // splitContainer
        // 
        splitContainer.Dock = DockStyle.Fill;
        splitContainer.FixedPanel = FixedPanel.Panel1;
        splitContainer.Location = new Point(0, 24);
        splitContainer.Name = "splitContainer";
        splitContainer.Panel1.Controls.Add(documentListView);
        splitContainer.Panel2.Controls.Add(layoutPanel);
        splitContainer.Panel2.Controls.Add(toolPanel);
        splitContainer.Size = new Size(1240, 715);
        splitContainer.SplitterDistance = 270;
        splitContainer.TabIndex = 1;
        splitContainer.MouseUp += SplitContainer_MouseUp;
        // 
        // documentListView
        // 
        documentListView.Columns.AddRange(new ColumnHeader[] { nameColumn, statusColumn });
        documentListView.Dock = DockStyle.Fill;
        documentListView.FullRowSelect = true;
        documentListView.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        documentListView.HideSelection = false;
        documentListView.Name = "documentListView";
        documentListView.ShowItemToolTips = true;
        documentListView.TabIndex = 0;
        documentListView.UseCompatibleStateImageBehavior = false;
        documentListView.View = View.Details;
        documentListView.SelectedIndexChanged += DocumentListView_SelectedIndexChanged;
        documentListView.KeyDown += DocumentListView_KeyDown;
        // 
        // nameColumn
        // 
        nameColumn.Text = "Name";
        nameColumn.Width = 170;
        // 
        // statusColumn
        // 
        statusColumn.Text = "Status";
        statusColumn.Width = 70;
        // 
        // layoutPanel
        // 
        layoutPanel.ColumnCount = 1;
        layoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutPanel.Controls.Add(namePanel, 0, 0);
        layoutPanel.Controls.Add(editorSplitContainer, 0, 1);
        layoutPanel.Dock = DockStyle.Fill;
        layoutPanel.Name = "layoutPanel";
        layoutPanel.RowCount = 2;
        layoutPanel.RowStyles.Add(new RowStyle());
        layoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutPanel.TabIndex = 0;
        // 
        // namePanel
        // 
        namePanel.AutoSize = true;
        namePanel.Controls.Add(nameLabel);
        namePanel.Controls.Add(nameTextBox);
        namePanel.Dock = DockStyle.Fill;
        namePanel.Name = "namePanel";
        namePanel.TabIndex = 0;
        namePanel.WrapContents = false;
        // 
        // nameLabel
        // 
        nameLabel.Anchor = AnchorStyles.Left;
        nameLabel.AutoSize = true;
        nameLabel.Margin = new Padding(3, 0, 0, 0);
        nameLabel.Name = "nameLabel";
        nameLabel.TabIndex = 0;
        nameLabel.Text = "&Name:";
        // 
        // nameTextBox
        // 
        nameTextBox.Anchor = AnchorStyles.Left;
        nameTextBox.Name = "nameTextBox";
        nameTextBox.Size = new Size(240, 23);
        nameTextBox.TabIndex = 1;
        nameTextBox.TextChanged += NameTextBox_TextChanged;
        // 
        // toolPanel
        // 
        toolPanel.AutoSize = true;
        toolPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        toolPanel.Controls.Add(toolsLabel);
        toolPanel.Controls.Add(toolsPanel);
        toolPanel.Controls.Add(sizeLabel);
        toolPanel.Controls.Add(sizePanel);
        toolPanel.Controls.Add(imageLabel);
        toolPanel.Controls.Add(imagePanel);
        toolPanel.Controls.Add(moveLabel);
        toolPanel.Controls.Add(movePanel);
        toolPanel.Controls.Add(previewLabel);
        toolPanel.Controls.Add(colorPanel);
        toolPanel.Controls.Add(displayPhoto);
        toolPanel.Dock = DockStyle.Right;
        toolPanel.FlowDirection = FlowDirection.TopDown;
        toolPanel.Name = "toolPanel";
        toolPanel.Padding = new Padding(4, 0, 4, 0);
        toolPanel.TabIndex = 1;
        toolPanel.WrapContents = false;
        // 
        // toolsLabel
        // 
        toolsLabel.AutoSize = true;
        toolsLabel.ForeColor = SystemColors.GrayText;
        toolsLabel.Margin = new Padding(3, 4, 3, 2);
        toolsLabel.Name = "toolsLabel";
        toolsLabel.TabIndex = 0;
        toolsLabel.Text = "Werkzeuge";
        // 
        // toolsPanel
        // 
        toolsPanel.AutoSize = true;
        toolsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        toolsPanel.ColumnCount = 4;
        toolsPanel.ColumnStyles.Add(new ColumnStyle());
        toolsPanel.ColumnStyles.Add(new ColumnStyle());
        toolsPanel.ColumnStyles.Add(new ColumnStyle());
        toolsPanel.ColumnStyles.Add(new ColumnStyle());
        toolsPanel.Controls.Add(penButton, 0, 0);
        toolsPanel.Controls.Add(eraserButton, 1, 0);
        toolsPanel.Controls.Add(fillButton, 2, 0);
        toolsPanel.Controls.Add(lineButton, 3, 0);
        toolsPanel.Controls.Add(rectangleButton, 0, 1);
        toolsPanel.Controls.Add(circleButton, 1, 1);
        toolsPanel.Margin = new Padding(0);
        toolsPanel.Name = "toolsPanel";
        toolsPanel.RowCount = 2;
        toolsPanel.RowStyles.Add(new RowStyle());
        toolsPanel.RowStyles.Add(new RowStyle());
        toolsPanel.TabIndex = 1;
        // 
        // penButton
        // 
        penButton.Appearance = Appearance.Button;
        penButton.Checked = true;
        penButton.TabStop = true;
        penButton.FlatAppearance.BorderSize = 0;
        penButton.FlatAppearance.CheckedBackColor = Color.FromArgb(173, 211, 245);
        penButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        penButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        penButton.FlatStyle = FlatStyle.Flat;
        penButton.Margin = new Padding(1);
        penButton.Name = "penButton";
        penButton.Size = new Size(38, 38);
        penButton.TabIndex = 0;
        penButton.CheckedChanged += ToolButton_CheckedChanged;
        // 
        // eraserButton
        // 
        eraserButton.Appearance = Appearance.Button;
        eraserButton.FlatAppearance.BorderSize = 0;
        eraserButton.FlatAppearance.CheckedBackColor = Color.FromArgb(173, 211, 245);
        eraserButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        eraserButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        eraserButton.FlatStyle = FlatStyle.Flat;
        eraserButton.Margin = new Padding(1);
        eraserButton.Name = "eraserButton";
        eraserButton.Size = new Size(38, 38);
        eraserButton.TabIndex = 1;
        eraserButton.CheckedChanged += ToolButton_CheckedChanged;
        // 
        // fillButton
        // 
        fillButton.Appearance = Appearance.Button;
        fillButton.FlatAppearance.BorderSize = 0;
        fillButton.FlatAppearance.CheckedBackColor = Color.FromArgb(173, 211, 245);
        fillButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        fillButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        fillButton.FlatStyle = FlatStyle.Flat;
        fillButton.Margin = new Padding(1);
        fillButton.Name = "fillButton";
        fillButton.Size = new Size(38, 38);
        fillButton.TabIndex = 2;
        fillButton.CheckedChanged += ToolButton_CheckedChanged;
        // 
        // lineButton
        // 
        lineButton.Appearance = Appearance.Button;
        lineButton.FlatAppearance.BorderSize = 0;
        lineButton.FlatAppearance.CheckedBackColor = Color.FromArgb(173, 211, 245);
        lineButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        lineButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        lineButton.FlatStyle = FlatStyle.Flat;
        lineButton.Margin = new Padding(1);
        lineButton.Name = "lineButton";
        lineButton.Size = new Size(38, 38);
        lineButton.TabIndex = 3;
        lineButton.CheckedChanged += ToolButton_CheckedChanged;
        // 
        // rectangleButton
        // 
        rectangleButton.Appearance = Appearance.Button;
        rectangleButton.FlatAppearance.BorderSize = 0;
        rectangleButton.FlatAppearance.CheckedBackColor = Color.FromArgb(173, 211, 245);
        rectangleButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        rectangleButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        rectangleButton.FlatStyle = FlatStyle.Flat;
        rectangleButton.Margin = new Padding(1);
        rectangleButton.Name = "rectangleButton";
        rectangleButton.Size = new Size(38, 38);
        rectangleButton.TabIndex = 4;
        rectangleButton.CheckedChanged += ToolButton_CheckedChanged;
        // 
        // circleButton
        // 
        circleButton.Appearance = Appearance.Button;
        circleButton.FlatAppearance.BorderSize = 0;
        circleButton.FlatAppearance.CheckedBackColor = Color.FromArgb(173, 211, 245);
        circleButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        circleButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        circleButton.FlatStyle = FlatStyle.Flat;
        circleButton.Margin = new Padding(1);
        circleButton.Name = "circleButton";
        circleButton.Size = new Size(38, 38);
        circleButton.TabIndex = 5;
        circleButton.CheckedChanged += ToolButton_CheckedChanged;
        // 
        // sizeLabel
        // 
        sizeLabel.AutoSize = true;
        sizeLabel.ForeColor = SystemColors.GrayText;
        sizeLabel.Margin = new Padding(3, 10, 3, 2);
        sizeLabel.Name = "sizeLabel";
        sizeLabel.TabIndex = 2;
        sizeLabel.Text = "Stiftgröße";
        // 
        // sizePanel
        // 
        sizePanel.AutoSize = true;
        sizePanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        sizePanel.ColumnCount = 4;
        sizePanel.ColumnStyles.Add(new ColumnStyle());
        sizePanel.ColumnStyles.Add(new ColumnStyle());
        sizePanel.ColumnStyles.Add(new ColumnStyle());
        sizePanel.ColumnStyles.Add(new ColumnStyle());
        sizePanel.Controls.Add(size1Button, 0, 0);
        sizePanel.Controls.Add(size2Button, 1, 0);
        sizePanel.Controls.Add(size3Button, 2, 0);
        sizePanel.Margin = new Padding(0);
        sizePanel.Name = "sizePanel";
        sizePanel.RowCount = 1;
        sizePanel.RowStyles.Add(new RowStyle());
        sizePanel.TabIndex = 3;
        // 
        // size1Button
        // 
        size1Button.Appearance = Appearance.Button;
        size1Button.Checked = true;
        size1Button.TabStop = true;
        size1Button.FlatAppearance.BorderSize = 0;
        size1Button.FlatAppearance.CheckedBackColor = Color.FromArgb(173, 211, 245);
        size1Button.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        size1Button.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        size1Button.FlatStyle = FlatStyle.Flat;
        size1Button.Margin = new Padding(1);
        size1Button.Name = "size1Button";
        size1Button.Size = new Size(38, 38);
        size1Button.TabIndex = 0;
        size1Button.CheckedChanged += SizeButton_CheckedChanged;
        // 
        // size2Button
        // 
        size2Button.Appearance = Appearance.Button;
        size2Button.FlatAppearance.BorderSize = 0;
        size2Button.FlatAppearance.CheckedBackColor = Color.FromArgb(173, 211, 245);
        size2Button.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        size2Button.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        size2Button.FlatStyle = FlatStyle.Flat;
        size2Button.Margin = new Padding(1);
        size2Button.Name = "size2Button";
        size2Button.Size = new Size(38, 38);
        size2Button.TabIndex = 1;
        size2Button.CheckedChanged += SizeButton_CheckedChanged;
        // 
        // size3Button
        // 
        size3Button.Appearance = Appearance.Button;
        size3Button.FlatAppearance.BorderSize = 0;
        size3Button.FlatAppearance.CheckedBackColor = Color.FromArgb(173, 211, 245);
        size3Button.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        size3Button.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        size3Button.FlatStyle = FlatStyle.Flat;
        size3Button.Margin = new Padding(1);
        size3Button.Name = "size3Button";
        size3Button.Size = new Size(38, 38);
        size3Button.TabIndex = 2;
        size3Button.CheckedChanged += SizeButton_CheckedChanged;
        // 
        // imageLabel
        // 
        imageLabel.AutoSize = true;
        imageLabel.ForeColor = SystemColors.GrayText;
        imageLabel.Margin = new Padding(3, 10, 3, 2);
        imageLabel.Name = "imageLabel";
        imageLabel.TabIndex = 4;
        imageLabel.Text = "Bild";
        // 
        // imagePanel
        // 
        imagePanel.AutoSize = true;
        imagePanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        imagePanel.ColumnCount = 4;
        imagePanel.ColumnStyles.Add(new ColumnStyle());
        imagePanel.ColumnStyles.Add(new ColumnStyle());
        imagePanel.ColumnStyles.Add(new ColumnStyle());
        imagePanel.ColumnStyles.Add(new ColumnStyle());
        imagePanel.Controls.Add(undoButton, 0, 0);
        imagePanel.Controls.Add(redoButton, 1, 0);
        imagePanel.Controls.Add(gridButton, 2, 0);
        imagePanel.Controls.Add(invertButton, 3, 0);
        imagePanel.Controls.Add(clearButton, 0, 1);
        imagePanel.Margin = new Padding(0);
        imagePanel.Name = "imagePanel";
        imagePanel.RowCount = 2;
        imagePanel.RowStyles.Add(new RowStyle());
        imagePanel.RowStyles.Add(new RowStyle());
        imagePanel.TabIndex = 5;
        // 
        // undoButton
        // 
        undoButton.FlatAppearance.BorderSize = 0;
        undoButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        undoButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        undoButton.FlatStyle = FlatStyle.Flat;
        undoButton.Margin = new Padding(1);
        undoButton.Name = "undoButton";
        undoButton.Size = new Size(38, 38);
        undoButton.TabIndex = 0;
        undoButton.Click += UndoButton_Click;
        // 
        // redoButton
        // 
        redoButton.FlatAppearance.BorderSize = 0;
        redoButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        redoButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        redoButton.FlatStyle = FlatStyle.Flat;
        redoButton.Margin = new Padding(1);
        redoButton.Name = "redoButton";
        redoButton.Size = new Size(38, 38);
        redoButton.TabIndex = 1;
        redoButton.Click += RedoButton_Click;
        // 
        // gridButton
        // 
        gridButton.Appearance = Appearance.Button;
        gridButton.FlatAppearance.BorderSize = 0;
        gridButton.FlatAppearance.CheckedBackColor = Color.FromArgb(173, 211, 245);
        gridButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        gridButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        gridButton.FlatStyle = FlatStyle.Flat;
        gridButton.Margin = new Padding(1);
        gridButton.Name = "gridButton";
        gridButton.Size = new Size(38, 38);
        gridButton.TabIndex = 2;
        gridButton.CheckedChanged += GridButton_CheckedChanged;
        // 
        // invertButton
        // 
        invertButton.FlatAppearance.BorderSize = 0;
        invertButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        invertButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        invertButton.FlatStyle = FlatStyle.Flat;
        invertButton.Margin = new Padding(1);
        invertButton.Name = "invertButton";
        invertButton.Size = new Size(38, 38);
        invertButton.TabIndex = 3;
        invertButton.Click += InvertButton_Click;
        // 
        // clearButton
        // 
        clearButton.FlatAppearance.BorderSize = 0;
        clearButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        clearButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        clearButton.FlatStyle = FlatStyle.Flat;
        clearButton.Margin = new Padding(1);
        clearButton.Name = "clearButton";
        clearButton.Size = new Size(38, 38);
        clearButton.TabIndex = 4;
        clearButton.Click += ClearButton_Click;
        // 
        // moveLabel
        // 
        moveLabel.AutoSize = true;
        moveLabel.ForeColor = SystemColors.GrayText;
        moveLabel.Margin = new Padding(3, 10, 3, 2);
        moveLabel.Name = "moveLabel";
        moveLabel.TabIndex = 6;
        moveLabel.Text = "Verschieben";
        // 
        // movePanel
        // 
        movePanel.AutoSize = true;
        movePanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        movePanel.ColumnCount = 4;
        movePanel.ColumnStyles.Add(new ColumnStyle());
        movePanel.ColumnStyles.Add(new ColumnStyle());
        movePanel.ColumnStyles.Add(new ColumnStyle());
        movePanel.ColumnStyles.Add(new ColumnStyle());
        movePanel.Controls.Add(leftButton, 0, 0);
        movePanel.Controls.Add(rightButton, 1, 0);
        movePanel.Controls.Add(upButton, 2, 0);
        movePanel.Controls.Add(downButton, 3, 0);
        movePanel.Margin = new Padding(0);
        movePanel.Name = "movePanel";
        movePanel.RowCount = 1;
        movePanel.RowStyles.Add(new RowStyle());
        movePanel.TabIndex = 7;
        // 
        // leftButton
        // 
        leftButton.FlatAppearance.BorderSize = 0;
        leftButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        leftButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        leftButton.FlatStyle = FlatStyle.Flat;
        leftButton.Margin = new Padding(1);
        leftButton.Name = "leftButton";
        leftButton.Size = new Size(38, 38);
        leftButton.TabIndex = 0;
        leftButton.Click += LeftButton_Click;
        // 
        // rightButton
        // 
        rightButton.FlatAppearance.BorderSize = 0;
        rightButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        rightButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        rightButton.FlatStyle = FlatStyle.Flat;
        rightButton.Margin = new Padding(1);
        rightButton.Name = "rightButton";
        rightButton.Size = new Size(38, 38);
        rightButton.TabIndex = 1;
        rightButton.Click += RightButton_Click;
        // 
        // upButton
        // 
        upButton.FlatAppearance.BorderSize = 0;
        upButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        upButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        upButton.FlatStyle = FlatStyle.Flat;
        upButton.Margin = new Padding(1);
        upButton.Name = "upButton";
        upButton.Size = new Size(38, 38);
        upButton.TabIndex = 2;
        upButton.Click += UpButton_Click;
        // 
        // downButton
        // 
        downButton.FlatAppearance.BorderSize = 0;
        downButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        downButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        downButton.FlatStyle = FlatStyle.Flat;
        downButton.Margin = new Padding(1);
        downButton.Name = "downButton";
        downButton.Size = new Size(38, 38);
        downButton.TabIndex = 3;
        downButton.Click += DownButton_Click;
        // 
        // previewLabel
        // 
        previewLabel.AutoSize = true;
        previewLabel.ForeColor = SystemColors.GrayText;
        previewLabel.Margin = new Padding(3, 10, 3, 2);
        previewLabel.Name = "previewLabel";
        previewLabel.TabIndex = 8;
        previewLabel.Text = "Vorschau 1:1";
        // 
        // colorPanel
        // 
        colorPanel.AutoSize = true;
        colorPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        colorPanel.ColumnCount = 4;
        colorPanel.ColumnStyles.Add(new ColumnStyle());
        colorPanel.ColumnStyles.Add(new ColumnStyle());
        colorPanel.ColumnStyles.Add(new ColumnStyle());
        colorPanel.ColumnStyles.Add(new ColumnStyle());
        colorPanel.Controls.Add(whiteButton, 0, 0);
        colorPanel.Controls.Add(blueButton, 1, 0);
        colorPanel.Controls.Add(yellowButton, 2, 0);
        colorPanel.Controls.Add(yellowBlueButton, 3, 0);
        colorPanel.Margin = new Padding(0);
        colorPanel.Name = "colorPanel";
        colorPanel.RowCount = 1;
        colorPanel.RowStyles.Add(new RowStyle());
        colorPanel.TabIndex = 9;
        // 
        // whiteButton
        // 
        whiteButton.Appearance = Appearance.Button;
        whiteButton.TabStop = true;
        whiteButton.FlatAppearance.BorderSize = 0;
        whiteButton.FlatAppearance.CheckedBackColor = Color.FromArgb(173, 211, 245);
        whiteButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        whiteButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        whiteButton.FlatStyle = FlatStyle.Flat;
        whiteButton.Margin = new Padding(1);
        whiteButton.Name = "whiteButton";
        whiteButton.Size = new Size(38, 38);
        whiteButton.TabIndex = 0;
        whiteButton.CheckedChanged += ColorButton_CheckedChanged;
        // 
        // blueButton
        // 
        blueButton.Appearance = Appearance.Button;
        blueButton.FlatAppearance.BorderSize = 0;
        blueButton.FlatAppearance.CheckedBackColor = Color.FromArgb(173, 211, 245);
        blueButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        blueButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        blueButton.FlatStyle = FlatStyle.Flat;
        blueButton.Margin = new Padding(1);
        blueButton.Name = "blueButton";
        blueButton.Size = new Size(38, 38);
        blueButton.TabIndex = 1;
        blueButton.CheckedChanged += ColorButton_CheckedChanged;
        // 
        // yellowButton
        // 
        yellowButton.Appearance = Appearance.Button;
        yellowButton.FlatAppearance.BorderSize = 0;
        yellowButton.FlatAppearance.CheckedBackColor = Color.FromArgb(173, 211, 245);
        yellowButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        yellowButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        yellowButton.FlatStyle = FlatStyle.Flat;
        yellowButton.Margin = new Padding(1);
        yellowButton.Name = "yellowButton";
        yellowButton.Size = new Size(38, 38);
        yellowButton.TabIndex = 2;
        yellowButton.CheckedChanged += ColorButton_CheckedChanged;
        // 
        // yellowBlueButton
        // 
        yellowBlueButton.Appearance = Appearance.Button;
        yellowBlueButton.FlatAppearance.BorderSize = 0;
        yellowBlueButton.FlatAppearance.CheckedBackColor = Color.FromArgb(173, 211, 245);
        yellowBlueButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 211, 245);
        yellowBlueButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 233, 249);
        yellowBlueButton.FlatStyle = FlatStyle.Flat;
        yellowBlueButton.Margin = new Padding(1);
        yellowBlueButton.Name = "yellowBlueButton";
        yellowBlueButton.Size = new Size(38, 38);
        yellowBlueButton.TabIndex = 3;
        yellowBlueButton.CheckedChanged += ColorButton_CheckedChanged;
        // 
        // displayPhoto
        // 
        displayPhoto.Margin = new Padding(0, 4, 0, 0);
        displayPhoto.Name = "displayPhoto";
        displayPhoto.Size = new Size(160, 164);
        displayPhoto.TabIndex = 10;
        displayPhoto.TabStop = false;
        // 
        // toolTip
        // 
        // 
        // editorSplitContainer
        // 
        editorSplitContainer.BackColor = SystemColors.ControlDark;
        editorSplitContainer.Dock = DockStyle.Fill;
        editorSplitContainer.Name = "editorSplitContainer";
        editorSplitContainer.Orientation = Orientation.Horizontal;
        editorSplitContainer.Panel1.BackColor = SystemColors.Control;
        editorSplitContainer.Panel1.Controls.Add(editor);
        editorSplitContainer.Panel1MinSize = 140;
        editorSplitContainer.Panel2.BackColor = SystemColors.Control;
        editorSplitContainer.Panel2.Controls.Add(codeTextBox);
        editorSplitContainer.Panel2MinSize = 60;
        editorSplitContainer.Size = new Size(780, 680);
        editorSplitContainer.SplitterDistance = 450;
        editorSplitContainer.SplitterWidth = 5;
        editorSplitContainer.TabIndex = 1;
        editorSplitContainer.TabStop = false;
        editorSplitContainer.MouseUp += SplitContainer_MouseUp;
        // 
        // editor
        // 
        editor.Cursor = Cursors.Cross;
        editor.Dock = DockStyle.Fill;
        editor.Name = "editor";
        editor.TabIndex = 1;
        editor.BitmapChanged += Editor_BitmapChanged;
        editor.StrokeCompleted += Editor_StrokeCompleted;
        editor.PixelHovered += Editor_PixelHovered;
        // 
        // codeContextMenu
        // 
        codeContextMenu.Items.AddRange(new ToolStripItem[] { copySelectionMenuItem, selectAllMenuItem });
        codeContextMenu.Name = "codeContextMenu";
        codeContextMenu.Opening += CodeContextMenu_Opening;
        // 
        // copySelectionMenuItem
        // 
        copySelectionMenuItem.Name = "copySelectionMenuItem";
        copySelectionMenuItem.ShortcutKeyDisplayString = "Strg+C";
        copySelectionMenuItem.Text = "&Kopieren";
        copySelectionMenuItem.Click += CopySelectionMenuItem_Click;
        // 
        // selectAllMenuItem
        // 
        selectAllMenuItem.Name = "selectAllMenuItem";
        selectAllMenuItem.ShortcutKeyDisplayString = "Strg+A";
        selectAllMenuItem.Text = "&Alles auswählen";
        selectAllMenuItem.Click += SelectAllMenuItem_Click;
        // 
        // codeTextBox
        // 
        codeTextBox.ContextMenuStrip = codeContextMenu;
        codeTextBox.Dock = DockStyle.Fill;
        codeTextBox.Font = new Font("Consolas", 9F);
        codeTextBox.Multiline = true;
        codeTextBox.Name = "codeTextBox";
        codeTextBox.ReadOnly = true;
        codeTextBox.ScrollBars = ScrollBars.Both;
        codeTextBox.TabIndex = 2;
        codeTextBox.WordWrap = false;
        // 
        // statusStrip
        // 
        statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel, positionLabel });
        statusStrip.Location = new Point(0, 739);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1240, 22);
        statusStrip.TabIndex = 2;
        // 
        // statusLabel
        // 
        statusLabel.Name = "statusLabel";
        statusLabel.Spring = true;
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // positionLabel
        // 
        positionLabel.Name = "positionLabel";
        // 
        // openFileDialog
        // 
        openFileDialog.Filter = "Bitmaps und C-Dateien|*.bmp;*.h;*.hpp;*.c;*.cpp;*.ino;*.txt|Bitmap (*.bmp)|*.bmp";
        openFileDialog.Multiselect = true;
        // 
        // folderBrowserDialog
        // 
        folderBrowserDialog.Description = "Ordner mit BMP-Dateien";
        folderBrowserDialog.ShowNewFolderButton = false;
        folderBrowserDialog.UseDescriptionForTitle = true;
        // 
        // saveCodeDialog
        // 
        saveCodeDialog.DefaultExt = "h";
        saveCodeDialog.Filter = "C-Header (*.h)|*.h|Textdatei (*.txt)|*.txt";
        // 
        // saveBmpDialog
        // 
        saveBmpDialog.DefaultExt = "bmp";
        saveBmpDialog.Filter = "Bitmap (*.bmp)|*.bmp";
        // 
        // MainForm
        // 
        AllowDrop = true;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1240, 761);
        Controls.Add(splitContainer);
        Controls.Add(menuStrip);
        Controls.Add(statusStrip);
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(985, 680);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bitmap Converter (SSD1306, 128 x 64)";
        DragDrop += MainForm_DragDrop;
        DragEnter += MainForm_DragEnter;
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        splitContainer.Panel1.ResumeLayout(false);
        splitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
        splitContainer.ResumeLayout(false);
        editorSplitContainer.Panel1.ResumeLayout(false);
        editorSplitContainer.Panel2.ResumeLayout(false);
        editorSplitContainer.Panel2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)editorSplitContainer).EndInit();
        editorSplitContainer.ResumeLayout(false);
        layoutPanel.ResumeLayout(false);
        layoutPanel.PerformLayout();
        namePanel.ResumeLayout(false);
        namePanel.PerformLayout();
        toolPanel.ResumeLayout(false);
        toolPanel.PerformLayout();
        toolsPanel.ResumeLayout(false);
        toolsPanel.PerformLayout();
        sizePanel.ResumeLayout(false);
        sizePanel.PerformLayout();
        imagePanel.ResumeLayout(false);
        imagePanel.PerformLayout();
        movePanel.ResumeLayout(false);
        movePanel.PerformLayout();
        colorPanel.ResumeLayout(false);
        colorPanel.PerformLayout();
        codeContextMenu.ResumeLayout(false);
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip;
    private ToolStripMenuItem fileMenu;
    private ToolStripMenuItem newMenuItem;
    private ToolStripMenuItem openMenuItem;
    private ToolStripMenuItem openFolderMenuItem;
    private ToolStripSeparator fileSeparator1;
    private ToolStripMenuItem saveMenuItem;
    private ToolStripMenuItem saveAllMenuItem;
    private ToolStripMenuItem saveBmpMenuItem;
    private ToolStripSeparator fileSeparator2;
    private ToolStripMenuItem closeProjectMenuItem;
    private ToolStripMenuItem exitMenuItem;
    private ToolStripMenuItem editMenu;
    private ToolStripMenuItem undoMenuItem;
    private ToolStripMenuItem redoMenuItem;
    private ToolStripSeparator editMenuSeparator1;
    private ToolStripMenuItem copyMenuItem;
    private ToolStripMenuItem copyAllMenuItem;
    private ToolStripSeparator editMenuSeparator2;
    private ToolStripMenuItem duplicateMenuItem;
    private ToolStripMenuItem removeMenuItem;
    private ToolStripMenuItem languageMenu;
    private ToolStripMenuItem germanMenuItem;
    private ToolStripMenuItem englishMenuItem;
    private ToolStripMenuItem helpMenu;
    private ToolStripMenuItem aboutMenuItem;
    private SplitContainer splitContainer;
    private ListView documentListView;
    private ColumnHeader nameColumn;
    private ColumnHeader statusColumn;
    private TableLayoutPanel layoutPanel;
    private FlowLayoutPanel namePanel;
    private Label nameLabel;
    private TextBox nameTextBox;
    private FlowLayoutPanel toolPanel;
    private Label toolsLabel;
    private TableLayoutPanel toolsPanel;
    private RadioButton penButton;
    private RadioButton eraserButton;
    private RadioButton fillButton;
    private RadioButton lineButton;
    private RadioButton rectangleButton;
    private RadioButton circleButton;
    private Label sizeLabel;
    private TableLayoutPanel sizePanel;
    private RadioButton size1Button;
    private RadioButton size2Button;
    private RadioButton size3Button;
    private Label imageLabel;
    private TableLayoutPanel imagePanel;
    private Button undoButton;
    private Button redoButton;
    private CheckBox gridButton;
    private Button invertButton;
    private Button clearButton;
    private Label moveLabel;
    private TableLayoutPanel movePanel;
    private Button leftButton;
    private Button rightButton;
    private Button upButton;
    private Button downButton;
    private Label previewLabel;
    private TableLayoutPanel colorPanel;
    private RadioButton whiteButton;
    private RadioButton blueButton;
    private RadioButton yellowButton;
    private RadioButton yellowBlueButton;
    private DisplayPhoto displayPhoto;
    private ToolTip toolTip;
    private SplitContainer editorSplitContainer;
    private PixelEditor editor;
    private ContextMenuStrip codeContextMenu;
    private ToolStripMenuItem copySelectionMenuItem;
    private ToolStripMenuItem selectAllMenuItem;
    private TextBox codeTextBox;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;
    private ToolStripStatusLabel positionLabel;
    private OpenFileDialog openFileDialog;
    private FolderBrowserDialog folderBrowserDialog;
    private SaveFileDialog saveCodeDialog;
    private SaveFileDialog saveBmpDialog;
}
