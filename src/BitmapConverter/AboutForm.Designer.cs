namespace BitmapConverter;

partial class  AboutForm
{
    /// <summary>Required designer variable.</summary>
    private System.ComponentModel.IContainer components = null!;

    /// <summary>Clean up any resources being used.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            // PictureBox does not dispose its image.
            iconPictureBox?.Image?.Dispose();
            components?.Dispose();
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
        iconPictureBox = new PictureBox();
        titleLabel = new Label();
        versionLabel = new Label();
        runtimeLabel = new Label();
        descriptionLabel = new Label();
        okButton = new Button();
        label1 = new Label();
        ((System.ComponentModel.ISupportInitialize)iconPictureBox).BeginInit();
        SuspendLayout();
        // 
        // iconPictureBox
        // 
        iconPictureBox.Location = new Point(16, 16);
        iconPictureBox.Name = "iconPictureBox";
        iconPictureBox.Size = new Size(96, 96);
        iconPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        iconPictureBox.TabIndex = 0;
        iconPictureBox.TabStop = false;
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        titleLabel.Location = new Point(128, 14);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(170, 25);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Bitmap Converter";
        // 
        // versionLabel
        // 
        versionLabel.AutoSize = true;
        versionLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        versionLabel.Location = new Point(129, 46);
        versionLabel.Name = "versionLabel";
        versionLabel.Size = new Size(61, 20);
        versionLabel.TabIndex = 2;
        versionLabel.Text = "Version";
        // 
        // runtimeLabel
        // 
        runtimeLabel.AutoSize = true;
        runtimeLabel.ForeColor = SystemColors.GrayText;
        runtimeLabel.Location = new Point(130, 70);
        runtimeLabel.Name = "runtimeLabel";
        runtimeLabel.Size = new Size(32, 15);
        runtimeLabel.TabIndex = 3;
        runtimeLabel.Text = ".NET";
        // 
        // descriptionLabel
        // 
        descriptionLabel.Location = new Point(130, 98);
        descriptionLabel.Name = "descriptionLabel";
        descriptionLabel.Size = new Size(290, 67);
        descriptionLabel.TabIndex = 4;
        descriptionLabel.Text = "SSD1306 Display Converter. Converts 1-bit-per-pixel bitmaps (128 x 64 pixels) into C arrays for SSD1306 displays. Allows for the creation and editing of bitmaps, including as a list. ";
        // 
        // okButton
        // 
        okButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        okButton.DialogResult = DialogResult.OK;
        okButton.Location = new Point(335, 198);
        okButton.Name = "okButton";
        okButton.Size = new Size(85, 27);
        okButton.TabIndex = 0;
        okButton.Text = "OK";
        okButton.UseVisualStyleBackColor = true;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(130, 165);
        label1.Name = "label1";
        label1.Size = new Size(133, 15);
        label1.TabIndex = 5;
        label1.Text = "build 2026 by Dremwilly";
        // 
        // AboutForm
        // 
        AcceptButton = okButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = okButton;
        ClientSize = new Size(434, 237);
        Controls.Add(label1);
        Controls.Add(iconPictureBox);
        Controls.Add(titleLabel);
        Controls.Add(versionLabel);
        Controls.Add(runtimeLabel);
        Controls.Add(descriptionLabel);
        Controls.Add(okButton);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AboutForm";
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Info";
        ((System.ComponentModel.ISupportInitialize)iconPictureBox).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private PictureBox iconPictureBox;
    private Label titleLabel;
    private Label versionLabel;
    private Label runtimeLabel;
    private Label descriptionLabel;
    private Button okButton;
    private Label label1;
}
