using System.Globalization;

namespace BitmapConverter.Core;

/// <summary>Languages of the user interface.</summary>
public enum Language
{
    /// <summary>German.</summary>
    German,

    /// <summary>English.</summary>
    English,
}

/// <summary>
/// All texts shown to the user, with both translations side by side. The texts are evaluated on
/// every access, so they follow a change of <see cref="Language"/> immediately.
/// An ampersand marks the access key of a menu item or label.
/// </summary>
public static class Texts
{
    /// <summary>Current language of all texts.</summary>
    public static Language Language { get; set; } = GetDefaultLanguage(CultureInfo.CurrentUICulture);

    /// <summary>Returns German for all German-speaking regions, otherwise English.</summary>
    public static Language GetDefaultLanguage(CultureInfo culture) =>
        culture.TwoLetterISOLanguageName == "de" ? Language.German : Language.English;

    /// <summary>
    /// Translates the key names of a shortcut given in English, e.g. "Ctrl+Shift+S".
    /// </summary>
    public static string Shortcut(string keys) => Language == Language.German
        ? keys.Replace("Ctrl", "Strg").Replace("Shift", "Umschalt").Replace("Del", "Entf")
        : keys;

    /// <summary>Returns the text for the current language.</summary>
    private static string Pick(string german, string english) =>
        Language == Language.German ? german : english;

    #region Menu

    /// <summary>"File"</summary>
    public static string FileMenu => Pick("&Datei", "&File");

    /// <summary>"New"</summary>
    public static string New => Pick("&Neu", "&New");

    /// <summary>"Open..."</summary>
    public static string Open => Pick("Ö&ffnen...", "&Open...");

    /// <summary>"Open folder..."</summary>
    public static string OpenFolder => Pick("O&rdner öffnen...", "Open &folder...");

    /// <summary>"Save C code..."</summary>
    public static string SaveCode => Pick("C-Code &speichern...", "&Save C code...");

    /// <summary>"Save all as C code..."</summary>
    public static string SaveAllCode => Pick("&Alle als C-Code speichern...", "Save &all as C code...");

    /// <summary>"Save as BMP..."</summary>
    public static string SaveBmp => Pick("Als &BMP speichern...", "Save as &BMP...");

    /// <summary>"Close project"</summary>
    public static string CloseProject => Pick("Projekt sch&ließen", "&Close project");

    /// <summary>"Exit"</summary>
    public static string Exit => Pick("B&eenden", "E&xit");

    /// <summary>"Edit"</summary>
    public static string EditMenu => Pick("&Bearbeiten", "&Edit");

    /// <summary>"Undo"</summary>
    public static string UndoMenu => Pick("&Rückgängig", "&Undo");

    /// <summary>"Redo"</summary>
    public static string RedoMenu => Pick("&Wiederholen", "&Redo");

    /// <summary>"Copy C code"</summary>
    public static string CopyCode => Pick("C-Code &kopieren", "&Copy C code");

    /// <summary>"Copy all as C code"</summary>
    public static string CopyAllCode => Pick("&Alle als C-Code kopieren", "Copy &all as C code");

    /// <summary>"Duplicate image"</summary>
    public static string Duplicate => Pick("Bild &duplizieren", "&Duplicate image");

    /// <summary>"Remove image"</summary>
    public static string Remove => Pick("Bild &entfernen", "Re&move image");

    /// <summary>"Language"</summary>
    public static string LanguageMenu => Pick("&Sprache", "&Language");

    /// <summary>"Help"</summary>
    public static string HelpMenu => Pick("&Hilfe", "&Help");

    /// <summary>"About..."</summary>
    public static string About => Pick("&Info...", "&About...");

    #endregion

    #region Tool panel

    /// <summary>"Tools"</summary>
    public static string ToolsSection => Pick("Werkzeuge", "Tools");

    /// <summary>"Pen size"</summary>
    public static string SizeSection => Pick("Stiftgröße", "Pen size");

    /// <summary>"Image"</summary>
    public static string ImageSection => Pick("Bild", "Image");

    /// <summary>"Move"</summary>
    public static string MoveSection => Pick("Verschieben", "Move");

    /// <summary>"Preview 1:1"</summary>
    public static string PreviewSection => Pick("Vorschau 1:1", "Preview 1:1");

    /// <summary>"Copy"</summary>
    public static string Copy => Pick("&Kopieren", "&Copy");

    /// <summary>"Select all"</summary>
    public static string SelectAll => Pick("&Alles auswählen", "Select &all");

    /// <summary>"Name:"</summary>
    public static string Name => Pick("&Name:", "&Name:");

    /// <summary>"Pen"</summary>
    public static string Pen => Pick("Stift", "Pen");

    /// <summary>"Draw freehand: left sets, right clears"</summary>
    public static string PenTip => Pick(
        "Freihand zeichnen: links setzen, rechts löschen",
        "Draw freehand: left sets, right clears");

    /// <summary>"Eraser"</summary>
    public static string Eraser => Pick("Radiergummi", "Eraser");

    /// <summary>"Clear pixels, as wide as the pen size"</summary>
    public static string EraserTip => Pick(
        "Pixel löschen, Breite wie Stiftgröße",
        "Clear pixels, as wide as the pen size");

    /// <summary>"Line"</summary>
    public static string Line => Pick("Linie", "Line");

    /// <summary>"Drag a line"</summary>
    public static string LineTip => Pick("Linie ziehen", "Drag a line");

    /// <summary>"Rectangle"</summary>
    public static string Rectangle => Pick("Rechteck", "Rectangle");

    /// <summary>"Drag a rectangle"</summary>
    public static string RectangleTip => Pick("Rechteck aufziehen", "Drag a rectangle");

    /// <summary>"Circle"</summary>
    public static string Circle => Pick("Kreis", "Circle");

    /// <summary>"Drag a circle from its center"</summary>
    public static string CircleTip => Pick(
        "Kreis vom Mittelpunkt aus aufziehen",
        "Drag a circle from its center");

    /// <summary>"Fill"</summary>
    public static string Fill => Pick("Füllen", "Fill");

    /// <summary>"Fill a connected area"</summary>
    public static string FillTip => Pick("Zusammenhängende Fläche füllen", "Fill a connected area");

    /// <summary>"[pixels] px"</summary>
    public static string PenSize(int pixels) => Pick($"{pixels} Pixel", $"{pixels} px");

    /// <summary>"Applies to pen, eraser, lines and shapes"</summary>
    public static string SizeTip => Pick(
        "Gilt für Stift, Radiergummi, Linien und Formen",
        "Applies to pen, eraser, lines and shapes");

    /// <summary>"Undo"</summary>
    public static string Undo => Pick("Rückgängig", "Undo");

    /// <summary>"Revert the last change (Ctrl+Z)"</summary>
    public static string UndoTip => Pick(
        "Letzte Änderung zurücknehmen (Strg+Z)",
        "Revert the last change (Ctrl+Z)");

    /// <summary>"Redo"</summary>
    public static string Redo => Pick("Wiederholen", "Redo");

    /// <summary>"Restore the last undone change (Ctrl+Y)"</summary>
    public static string RedoTip => Pick(
        "Zurückgenommene Änderung wiederherstellen (Strg+Y)",
        "Restore the last undone change (Ctrl+Y)");

    /// <summary>"Invert"</summary>
    public static string Invert => Pick("Invertieren", "Invert");

    /// <summary>"Toggle all pixels"</summary>
    public static string InvertTip => Pick("Alle Pixel umkehren", "Toggle all pixels");

    /// <summary>"Clear"</summary>
    public static string Clear => Pick("Leeren", "Clear");

    /// <summary>"Switch all pixels off"</summary>
    public static string ClearTip => Pick("Alle Pixel löschen", "Switch all pixels off");

    /// <summary>"Left"</summary>
    public static string MoveLeft => Pick("Nach links", "Left");

    /// <summary>"Right"</summary>
    public static string MoveRight => Pick("Nach rechts", "Right");

    /// <summary>"Up"</summary>
    public static string MoveUp => Pick("Nach oben", "Up");

    /// <summary>"Down"</summary>
    public static string MoveDown => Pick("Nach unten", "Down");

    /// <summary>"Move 1 pixel to the left"</summary>
    public static string MoveLeftTip => Pick("1 Pixel nach links schieben", "Move 1 pixel to the left");

    /// <summary>"Move 1 pixel to the right"</summary>
    public static string MoveRightTip => Pick("1 Pixel nach rechts schieben", "Move 1 pixel to the right");

    /// <summary>"Move 1 pixel up"</summary>
    public static string MoveUpTip => Pick("1 Pixel nach oben schieben", "Move 1 pixel up");

    /// <summary>"Move 1 pixel down"</summary>
    public static string MoveDownTip => Pick("1 Pixel nach unten schieben", "Move 1 pixel down");

    /// <summary>"Grid"</summary>
    public static string Grid => Pick("Raster", "Grid");

    /// <summary>"Show or hide the grid"</summary>
    public static string GridTip => Pick("Raster ein- oder ausblenden", "Show or hide the grid");

    /// <summary>"White"</summary>
    public static string ColorWhite => Pick("Weiß", "White");

    /// <summary>"Blue"</summary>
    public static string ColorBlue => Pick("Blau", "Blue");

    /// <summary>"Yellow"</summary>
    public static string ColorYellow => Pick("Gelb", "Yellow");

    /// <summary>"Yellow-blue"</summary>
    public static string ColorYellowBlue => Pick("Gelb-Blau", "Yellow-blue");

    /// <summary>"Pixel color of the display, only for the preview"</summary>
    public static string ColorTip => Pick(
        "Pixelfarbe des Displays, nur für die Vorschau",
        "Pixel color of the display, only for the preview");

    /// <summary>"Rows 1 to 16 yellow, blue below, only for the preview"</summary>
    public static string ColorYellowBlueTip => Pick(
        "Zeile 1 bis 16 gelb, darunter blau, nur für die Vorschau",
        "Rows 1 to 16 yellow, blue below, only for the preview");

    #endregion

    #region Dialogs

    /// <summary>"Bitmaps and C files"</summary>
    public static string OpenFilter => Pick(
        "Bitmaps und C-Dateien|*.bmp;*.h;*.hpp;*.c;*.cpp;*.ino;*.txt|Bitmap (*.bmp)|*.bmp",
        "Bitmaps and C files|*.bmp;*.h;*.hpp;*.c;*.cpp;*.ino;*.txt|Bitmap (*.bmp)|*.bmp");

    /// <summary>"C header (*.h)"</summary>
    public static string CodeFilter => Pick(
        "C-Header (*.h)|*.h|Textdatei (*.txt)|*.txt",
        "C header (*.h)|*.h|Text file (*.txt)|*.txt");

    /// <summary>"Folder with BMP files"</summary>
    public static string FolderDescription => Pick("Ordner mit BMP-Dateien", "Folder with BMP files");

    /// <summary>"About"</summary>
    public static string AboutTitle => Pick("Info", "About");

    /// <summary>
    /// "Converts 1-bit bitmaps with 128 x 64 pixels into C arrays for SSD1306 displays and edits them
    /// pixel by pixel."
    /// </summary>
    public static string AboutDescription => Pick(
        "SSD1306 Display Converter. Wandelt die 1-Bit per Pixel Bitmaps mit 128 x 64 Pixeln in C-Arrays für SSD1306-Displays um. Erlaubt das erstellen und bearbeiten der Bitmaps, auch als Liste.",
        "SSD1306 Display Converter. Converts 1-bit-per-pixel bitmaps (128 x 64 pixels) into C arrays for SSD1306 displays. Allows for the creation and editing of bitmaps, including as a list.");

    /// <summary>"No bitmaps found."</summary>
    public static string NoBitmapsFound => Pick("Keine Bitmaps gefunden.", "No bitmaps found.");

    /// <summary>"Save changes?"</summary>
    public static string SaveChanges => Pick("Änderungen sichern?", "Save changes?");

    /// <summary>"[images] with unsaved changes."</summary>
    public static string UnsavedChanges(int count) => Pick(
        $"{Images(count)} mit nicht gesicherten Änderungen.",
        $"{Images(count)} with unsaved changes.");

    /// <summary>"Save..."</summary>
    public static string SaveButton => Pick("&Sichern...", "&Save...");

    /// <summary>"Discard"</summary>
    public static string DiscardButton => Pick("&Verwerfen", "&Discard");

    /// <summary>"Cancel"</summary>
    public static string CancelButton => Pick("Abbrechen", "Cancel");

    /// <summary>"Replace"</summary>
    public static string ReplaceButton => Pick("&Ersetzen", "&Replace");

    /// <summary>"The modified image “[name]” cannot be saved: [reason]"</summary>
    public static string CannotSaveChanges(string name, string reason) => Pick(
        $"Das geänderte Bild „{name}“ kann nicht gesichert werden: {reason}",
        $"The modified image “{name}” cannot be saved: {reason}");

    /// <summary>"Replace file?"</summary>
    public static string ReplaceFile => Pick("Datei ersetzen?", "Replace file?");

    /// <summary>
    /// "[file] contains other code besides bitmap arrays (e.g. macros), which will be lost when the
    /// file is replaced."
    /// </summary>
    public static string ConfirmReplaceCode(string file) => Pick(
        $"{file} enthält außer Bitmap-Arrays noch weiteren Code (z. B. Makros), der beim Ersetzen verloren geht.",
        $"{file} contains other code besides bitmap arrays (e.g. macros), which will be lost when the file is replaced.");

    #endregion

    #region List and status bar

    /// <summary>"untitled"</summary>
    public static string NewImageName => Pick("neu", "untitled");

    /// <summary>"modified"</summary>
    public static string Modified => Pick("geändert", "modified");

    /// <summary>"Open a BMP (128 x 64, 1 bit), C header or folder, or drop it onto the window."</summary>
    public static string EmptyListHint => Pick(
        "BMP (128 x 64, 1 Bit), C-Header oder Ordner öffnen bzw. in das Fenster ziehen.",
        "Open a BMP (128 x 64, 1 bit), C header or folder, or drop it onto the window.");

    /// <summary>Number of images with the matching singular or plural form.</summary>
    public static string Images(int count) => count == 1
        ? Pick("1 Bild", "1 image")
        : Pick($"{count} Bilder", $"{count} images");

    /// <summary>"[count] of [total] images can be exported"</summary>
    public static string Exportable(int count, int total) => Pick(
        $"{count} von {total} Bildern exportierbar",
        $"{count} of {total} images can be exported");

    /// <summary>"[images] copied to the clipboard as C code."</summary>
    public static string Copied(int count) => Pick(
        $"{Images(count)} als C-Code in die Zwischenablage kopiert.",
        $"{Images(count)} copied to the clipboard as C code.");

    /// <summary>"[images] saved: [path]"</summary>
    public static string Saved(int count, string path) => Pick(
        $"{Images(count)} gespeichert: {path}",
        $"{Images(count)} saved: {path}");

    #endregion

    #region Reasons why an image cannot be used

    /// <summary>"Invalid name: only A-Z, a-z, 0-9 and _, no digit at the start, no C++ keyword."</summary>
    public static string InvalidName => Pick(
        "Ungültiger Name: nur A-Z, a-z, 0-9 und _, keine Ziffer am Anfang, kein C++-Schlüsselwort.",
        "Invalid name: only A-Z, a-z, 0-9 and _, no digit at the start, no C++ keyword.");

    /// <summary>"The name is used more than once."</summary>
    public static string DuplicateName => Pick(
        "Der Name ist mehrfach vorhanden.",
        "The name is used more than once.");

    /// <summary>"The file is not a Windows bitmap (BMP)."</summary>
    public static string NotABmp => Pick(
        "Die Datei ist kein Windows-Bitmap (BMP).",
        "The file is not a Windows bitmap (BMP).");

    /// <summary>"The BMP header is damaged or not supported."</summary>
    public static string UnsupportedBmpHeader => Pick(
        "Der BMP-Header ist beschädigt oder wird nicht unterstützt.",
        "The BMP header is damaged or not supported.");

    /// <summary>"The image must be 128 x 64 pixels, but is [width] x [height]."</summary>
    public static string WrongImageSize(long width, long height) => Pick(
        $"Das Bild muss {MonoBitmap.Width} x {MonoBitmap.Height} Pixel groß sein, ist aber {width} x {height}.",
        $"The image must be {MonoBitmap.Width} x {MonoBitmap.Height} pixels, but is {width} x {height}.");

    /// <summary>
    /// "The image must have a color depth of 1 bit, but has [bits] bits. In Paint, save it as
    /// “Monochrome Bitmap”."
    /// </summary>
    public static string WrongColorDepth(int bits) => Pick(
        $"Das Bild muss 1 Bit Farbtiefe haben, hat aber {bits} Bit. In Paint als „Monochrom-Bitmap“ speichern.",
        $"The image must have a color depth of 1 bit, but has {bits} bits. In Paint, save it as “Monochrome Bitmap”.");

    /// <summary>"Compressed bitmaps are not supported."</summary>
    public static string CompressedBmp => Pick(
        "Komprimierte Bitmaps werden nicht unterstützt.",
        "Compressed bitmaps are not supported.");

    /// <summary>"The BMP file is incomplete."</summary>
    public static string IncompleteBmp => Pick(
        "Die BMP-Datei ist unvollständig.",
        "The BMP file is incomplete.");

    /// <summary>"The file contains no bitmap arrays."</summary>
    public static string NoArraysFound => Pick(
        "Die Datei enthält keine Bitmap-Arrays.",
        "The file contains no bitmap arrays.");

    /// <summary>"Invalid value in the array: [value]"</summary>
    public static string InvalidArrayValue(string value) => Pick(
        $"Ungültiger Wert im Array: {value}",
        $"Invalid value in the array: {value}");

    /// <summary>"The array has [bytes] instead of 1024 bytes."</summary>
    public static string WrongArraySize(int bytes) => Pick(
        $"Das Array hat {bytes} statt {MonoBitmap.ByteCount} Bytes.",
        $"The array has {bytes} instead of {MonoBitmap.ByteCount} bytes.");

    #endregion
}
