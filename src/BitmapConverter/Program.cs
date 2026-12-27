namespace BitmapConverter;

/// <summary>Application entry point.</summary>
internal static class Program
{
    /// <summary>
    /// Applies the WinForms settings of the project file (high DPI, fonts) and shows the main window.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
