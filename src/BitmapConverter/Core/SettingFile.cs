namespace BitmapConverter.Core;

/// <summary>
/// Remembers a single selection of the user in a small text file. Problems with the file are
/// ignored on purpose: the worst result is that the program starts with the default value.
/// </summary>
/// <typeparam name="T">Type of the selection.</typeparam>
/// <param name="path">Full path of the file.</param>
/// <param name="codes">Text stored in the file for each possible value.</param>
public sealed class SettingFile<T>(string path, IReadOnlyDictionary<T, string> codes)
    where T : struct, Enum
{
    /// <summary>Returns the stored value, or null if there is none.</summary>
    public T? Load()
    {
        try
        {
            string text = File.ReadAllText(path).Trim();
            foreach ((T value, string code) in codes)
            {
                if (code == text)
                {
                    return value;
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // See the class description.
        }

        return null;
    }

    /// <summary>Stores the value and creates the folder if necessary.</summary>
    public void Save(T value)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, codes[value]);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // See the class description.
        }
    }
}

/// <summary>All selections that are kept until the next start of the program.</summary>
/// <param name="folder">Folder for the files; created when the first value is saved.</param>
public sealed class UserSettings(string folder)
{
    /// <summary>Language of the user interface.</summary>
    public SettingFile<Language> Language { get; } = new(
        Path.Combine(folder, "language.txt"),
        new Dictionary<Language, string>
        {
            [Core.Language.German] = "de",
            [Core.Language.English] = "en",
        });

    /// <summary>Pixel color of the display preview.</summary>
    public SettingFile<DisplayColor> DisplayColor { get; } = new(
        Path.Combine(folder, "display-color.txt"),
        new Dictionary<DisplayColor, string>
        {
            [Core.DisplayColor.White] = "white",
            [Core.DisplayColor.Blue] = "blue",
            [Core.DisplayColor.Yellow] = "yellow",
            [Core.DisplayColor.YellowBlue] = "yellow-blue",
        });
}
