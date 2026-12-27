# Bitmap Converter

**[English](#english)** | **[Deutsch](#deutsch)**

---

## English

Windows program that converts 1-bit bitmaps with 128 x 64 pixels into C arrays for SSD1306 displays
and lets you edit them with the intergarted Editor. The user interface is available in English and German.

![Main window](assets/screenshot-en.png)

### Features

- Load BMP files, whole folders and existing C files, also by drag and drop
- Image list with batch export: all images as C code in a single file
- Pixel editor with pen, eraser, line, rectangle, circle, fill, invert, clear, move and undo/redo
- Copy the C code to the clipboard or save it as a file
- Save images as 1-bit BMP
- Switch the language between English and German at any time

### Requirements

- Windows
- To run: .NET 10 Desktop Runtime
- To build: .NET SDK 10 or later, or Visual Studio 2026 with the .NET desktop workload

### Build and run

for x64: 
```
dotnet build BitmapConverter.slnx  /p:Platform="x64" -c Release
```
for ARM64: 
```
dotnet build BitmapConverter.slnx  /p:Platform="ARM64" -c Release
```

The program is then located at
`src\BitmapConverter\bin\Release\net10.0-windows\BitmapConverter.exe`.
In Visual Studio, open `BitmapConverter.slnx` and press F5.

The version number is defined by `<Version>` in `BitmapConverter.csproj` and shown in the title bar and
under *Help > About*.

### Usage

1. **Load images:** use *File > Open* or *Open folder*, or drop files and folders onto the window.
   *File > New* creates an empty image.
2. **Check the names:** the array has the same name as the image (`happy.bmp` becomes `happy`), which
   can be changed above the editor. Characters that C does not allow are replaced by `_`
   (`idle-blink-2.bmp` becomes `idle_blink_2`). Names that start with a digit or are C++ keywords, such
   as `default`, have to be changed before the export.
3. **Edit** the image if necessary. The C code below the editor is updated after every change.
   Drag the divider between editor and code to change their heights.
4. **Export** a single image or all images from the *File* (save) or *Edit* (copy) menu.
5. *File > Close project* empties the list without ending the program.

Images that cannot be exported are shown in red in the list together with the reason, for example a
wrong size or a name that is used twice. They are skipped when all images are exported.

Images with unsaved changes are marked as *modified*. This includes drawings, new names and copies.
Before they are lost, the program asks whether to save or discard them. Copying to the clipboard does
not count as saving.

**Input files**

| Type | Requirements |
|---|---|
| BMP | Exactly 128 x 64 pixels, 1 bit, uncompressed. In Paint, save as "Monochrome Bitmap". The lighter palette color becomes "pixel on". |
| C source (`.h`, `.hpp`, `.c`, `.cpp`, `.ino`, `.txt`) | Arrays of `unsigned char` or `uint8_t` with 1024 values. Macros are not evaluated. The names are kept. |

Images are never scaled or converted from grayscale. Opening a folder loads the BMP files directly
inside it, without subfolders.

**Drawing**

The tools are located on the right side of the window; a tooltip shows the name of each symbol.
Below them, a photo of the display shows the image in its original size (1:1) while you are drawing.
Select the pixel color of your display there: white, blue, yellow or yellow-blue (first 16 rows
yellow, the others blue). The color only affects the preview, not the C code or BMP files, and is remembered for the next start.
The left mouse button sets pixels, the right one clears them. The eraser clears with both buttons.
Line and rectangle are dragged from one end to the other, the circle is dragged from its center. Pen
sizes 1 to 3 also apply to the eraser, lines and shapes. *Fill* fills a connected area. The arrows
move the image by one pixel; pixels that leave the image are lost.

**Keyboard shortcuts**

| Keys | Action |
|---|---|
| Ctrl+N | New image |
| Ctrl+O / Ctrl+Shift+O | Open files / folder |
| Ctrl+S / Ctrl+Shift+S | Save C code of the image / of all images |
| Ctrl+W | Close project |
| Ctrl+Shift+C / Ctrl+Shift+A | Copy C code of the image / of all images |
| Ctrl+Z / Ctrl+Y | Undo / redo |
| Ctrl+D | Duplicate as next animation frame (`walk` becomes `walk_1`) |
| Del / Ctrl+A | Remove selected images / select all (in the list) |

**Language**

Select *Deutsch* or *English* in the *Language* menu. The change takes effect immediately and is
remembered in `%APPDATA%\BitmapConverter\language.txt`. On the first start, the program follows the
language of Windows. The file dialogs always use the Windows language.

### Output format

```c
// 'happy', 128x64px
const unsigned char happy [] PROGMEM = {
	0x00, 0x00, ... // 64 lines with 16 values each
};
```
[The Arduino sample project could bo download from here](Publish/Sample_Arduino_Sketch)

- 1024 bytes per image, row by row from top to bottom
- 8 horizontal pixels per byte, most significant bit on the left, 1 = pixel on
- Same layout as image2cpp "Horizontal - 1 bit per pixel". This is **not** the page layout of the
  SSD1306 memory. It fits functions such as `drawBitmap()` of the Adafruit GFX library.

The program writes only the array blocks. Paste them into your header file yourself; if you choose an
existing file that contains other code, such as macros, the program warns you before replacing
it.

### Project structure

| Path | Content |
|---|---|
| `src/BitmapConverter/Core` | Conversion, C parser, drawing functions, image list and all texts (`Texts.cs`). No dependency on the user interface. |
| `src/BitmapConverter` | WinForms user interface |

---

## Deutsch

Windows-Programm, das 1-Bit-Bitmaps mit 128 x 64 Pixeln in C-Arrays für SSD1306-Displays umwandelt.
Die Bilder lassen sich darin auch über den eignen Editor bearbeiten. Die Oberfläche gibt es auf Deutsch und
Englisch.

![Hauptfenster](assets/screenshot.png)

### Funktionen

- BMP-Dateien, ganze Ordner und vorhandene C-Dateien laden, auch per Drag & Drop
- Bildliste mit Batch-Export: alle Bilder als C-Code in einer Datei
- Pixel-Editor mit Stift, Radiergummi, Linie, Rechteck, Kreis, Füllen, Invertieren, Leeren,
  Verschieben und Rückgängig/Wiederholen
- C-Code in die Zwischenablage kopieren oder als Datei speichern
- Bilder als 1-Bit-BMP speichern
- Sprache jederzeit zwischen Deutsch und Englisch umschalten

### Voraussetzungen

- Windows
- Zum Ausführen: .NET 10 Desktop Runtime
- Zum Bauen: .NET SDK 10 oder neuer bzw. Visual Studio 2026 mit der Workload für .NET-Desktopentwicklung

### Bauen und starten

für x64: 
```
dotnet build BitmapConverter.slnx  /p:Platform="x64" -c Release
```
für ARM64: 
```
dotnet build BitmapConverter.slnx  /p:Platform="ARM64" -c Release
```

Das Programm liegt danach unter
`src\BitmapConverter\bin\Release\net10.0-windows\BitmapConverter.exe`.
In Visual Studio `BitmapConverter.slnx` öffnen und F5 drücken.

Die Versionsnummer steht als `<Version>` in `BitmapConverter.csproj` und erscheint in der Titelleiste
sowie unter *Hilfe > Info*.

### Bedienung

1. **Bilder laden:** über *Datei > Öffnen* bzw. *Ordner öffnen* oder Dateien und Ordner in das Fenster
   ziehen. *Datei > Neu* legt ein leeres Bild an.
2. **Namen prüfen:** Das Array heißt genauso wie das Bild (`happy.bmp` wird zu `happy`). Der Name lässt
   sich über dem Editor ändern. In C unzulässige Zeichen werden durch `_` ersetzt (`idle-blink-2.bmp`
   wird zu `idle_blink_2`). Namen, die mit einer Ziffer beginnen oder C++-Schlüsselwörter sind, z. B.
   `default`, müssen vor dem Export geändert werden.
3. **Bearbeiten**, falls nötig. Der C-Code unter dem Editor wird nach jeder Änderung aktualisiert.
   Die Trennlinie zwischen Editor und Code lässt sich ziehen, um beide in der Höhe anzupassen.
4. **Exportieren:** ein einzelnes Bild oder alle über das Menü *Datei* (Speichern) oder *Bearbeiten*
   (Kopieren).
5. *Datei > Projekt schließen* leert die Liste, ohne das Programm zu beenden.

Nicht exportierbare Bilder stehen rot und mit Grund in der Liste, z. B. bei falscher Größe oder doppelt
vergebenem Namen. Beim Export aller Bilder werden sie übersprungen.

Bilder mit ungesicherten Änderungen sind als *geändert* markiert. Dazu zählen Zeichnungen, neue Namen
und Kopien. Bevor sie verloren gehen, fragt das Programm, ob sie gesichert oder verworfen werden
sollen. Kopieren in die Zwischenablage gilt nicht als Sichern.

**Eingabedateien**

| Typ | Anforderungen |
|---|---|
| BMP | Genau 128 x 64 Pixel, 1 Bit, unkomprimiert. In Paint als „Monochrom-Bitmap“ speichern. Die hellere Palettenfarbe wird zu „Pixel an“. |
| C-Quelltext (`.h`, `.hpp`, `.c`, `.cpp`, `.ino`, `.txt`) | Arrays vom Typ `unsigned char` oder `uint8_t` mit 1024 Werten. Makros werden nicht ausgewertet. Die Namen bleiben erhalten. |

Bilder werden nie skaliert oder aus Graustufen umgerechnet. Beim Öffnen eines Ordners werden die
BMP-Dateien direkt darin geladen, ohne Unterordner.

**Zeichnen**

Die Werkzeuge liegen rechts im Fenster, ein Tooltip zeigt den Namen jedes Symbols.
Darunter zeigt ein Foto des Displays das Bild schon beim Zeichnen in Originalgröße (1:1). Dort lässt
sich die Pixelfarbe des eigenen Displays wählen: Weiß, Blau, Gelb oder Gelb-Blau (die ersten 16 Zeilen
gelb, der Rest blau). Die Farbe gilt nur für die Vorschau, nicht für C-Code und BMP-Dateien, und bleibt
für den nächsten Start gespeichert.
Die linke Maustaste setzt Pixel, die rechte löscht sie. Der Radiergummi löscht mit beiden Tasten.
Linie und Rechteck werden von einem Ende zum anderen gezogen, der Kreis vom Mittelpunkt aus. Die
Stiftgröße 1 bis 3 gilt auch für Radiergummi, Linien und Formen. *Füllen* füllt eine
zusammenhängende Fläche. Die Pfeile verschieben das Bild um einen Pixel; was dabei aus dem Bild
geschoben wird, geht verloren.

**Tastenkürzel**

| Tasten | Aktion |
|---|---|
| Strg+N | Neues Bild |
| Strg+O / Strg+Umschalt+O | Dateien / Ordner öffnen |
| Strg+S / Strg+Umschalt+S | C-Code des Bildes / aller Bilder speichern |
| Strg+W | Projekt schließen |
| Strg+Umschalt+C / Strg+Umschalt+A | C-Code des Bildes / aller Bilder kopieren |
| Strg+Z / Strg+Y | Rückgängig / Wiederholen |
| Strg+D | Als nächsten Animationsframe duplizieren (aus `walk` wird `walk_1`) |
| Entf / Strg+A | Ausgewählte Bilder entfernen / alle auswählen (in der Liste) |

**Sprache**

Im Menü *Sprache* *Deutsch* oder *English* wählen. Die Umstellung wirkt sofort und wird in
`%APPDATA%\BitmapConverter\language.txt` gespeichert. Beim ersten Start richtet sich das Programm nach
der Windows-Sprache. Die Dateidialoge erscheinen immer in der Windows-Sprache.

### Ausgabeformat

```c
// 'happy', 128x64px
const unsigned char happy [] PROGMEM = {
	0x00, 0x00, ... // 64 Zeilen mit je 16 Werten
};
```
[Das Arduino Bsp. Projekt ist hier verfügbar](Publish/Sample_Arduino_Sketch)
- 1024 Bytes pro Bild, zeilenweise von oben nach unten
- 8 horizontale Pixel pro Byte, höchstwertiges Bit links, 1 = Pixel an
- Gleiches Layout wie image2cpp „Horizontal - 1 bit per pixel“. Das ist **nicht** das Page-Layout des
  SSD1306-Speichers. Es passt zu Funktionen wie `drawBitmap()` der Adafruit-GFX-Bibliothek.

Das Programm schreibt nur die Array-Blöcke. In die eigene Header-Datei fügst du sie selbst ein. Wählst
du als Ziel eine vorhandene Datei mit weiterem Code, z. B. mit Makros, warnt das Programm vor dem
Ersetzen.

### Projektstruktur

| Pfad | Inhalt |
|---|---|
| `src/BitmapConverter/Core` | Konvertierung, C-Parser, Zeichenfunktionen, Bildliste und alle Texte (`Texts.cs`). Unabhängig von der Oberfläche. |
| `src/BitmapConverter` | WinForms-Oberfläche |

[Buy me a coffee](https://buymeacoffee.com/Dremwilly)
