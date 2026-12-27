using BitmapConverter.Core;
using System.Runtime.InteropServices;

namespace BitmapConverter;

/// <summary>Info box with version and a short description of the program.</summary>
internal sealed partial class AboutForm : Form
{
    /// <summary>Creates the dialog and fills in the translated texts and the version.</summary>
    public AboutForm()
    {
        InitializeComponent();

        Text = Texts.AboutTitle;
        descriptionLabel.Text = Texts.AboutDescription;

        versionLabel.Text = $"Version {AppInfo.Version}";
        runtimeLabel.Text = RuntimeInformation.FrameworkDescription;
        iconPictureBox.Image = AppIcon.LoadImage(128);
    }
}
