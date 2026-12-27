using BitmapConverter.Core;
using System.ComponentModel;

namespace BitmapConverter;

/// <summary>Drawing tools of the <see cref="PixelEditor"/>.</summary>
internal enum EditorTool
{
    /// <summary>Freehand drawing.</summary>
    Pen,

    /// <summary>Freehand clearing with either mouse button.</summary>
    Eraser,

    /// <summary>Straight line between press and release position.</summary>
    Line,

    /// <summary>Rectangle outline between two opposite corners.</summary>
    Rectangle,

    /// <summary>Circle outline around the press position.</summary>
    Circle,

    /// <summary>Fills a connected area.</summary>
    Fill,
}

/// <summary>
/// Preview with mouse drawing: the left button sets pixels, the right button clears them.
/// The eraser clears with both buttons.
/// The control only shows the result while drawing; the owner takes it over in
/// <see cref="StrokeCompleted"/>, so that a whole stroke becomes a single undo step.
/// </summary>
internal sealed class PixelEditor : DisplayPreview
{
    /// <summary>Button that started the current stroke, or None.</summary>
    private MouseButtons _strokeButton = MouseButtons.None;

    /// <summary>Image before the current stroke; base for the preview of lines and shapes.</summary>
    private MonoBitmap _strokeSource = MonoBitmap.Empty;

    /// <summary>Start point of lines and rectangles, center of circles, last point of freehand strokes.</summary>
    private Point _anchor;

    /// <summary>Raised when a stroke is finished. <see cref="DisplayPreview.Bitmap"/> holds the result.</summary>
    public event EventHandler? StrokeCompleted;

    /// <summary>Raised when the mouse moves over the control; null means outside of the display.</summary>
    public event EventHandler<Point?>? PixelHovered;

    /// <summary>Selected drawing tool.</summary>
    [DefaultValue(EditorTool.Pen)]
    public EditorTool Tool { get; set; }

    /// <summary>Pen size in pixels, also used for lines and shapes.</summary>
    [DefaultValue(1)]
    public int PenSize { get; set; } = 1;

    /// <summary>True while a mouse button is held down for drawing.</summary>
    [Browsable(false)]
    public bool IsDrawing => _strokeButton != MouseButtons.None;

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();

        if (Bitmap is null || IsDrawing || e.Button is not (MouseButtons.Left or MouseButtons.Right))
        {
            return;
        }

        _strokeButton = e.Button;
        _strokeSource = Bitmap;
        _anchor = ToPixel(e.Location);

        if (Tool == EditorTool.Fill)
        {
            Bitmap = BitmapOperations.Fill(Bitmap, _anchor.X, _anchor.Y, on: e.Button == MouseButtons.Left);
            CompleteStroke();
        }
        else
        {
            ContinueStroke(_anchor);
        }
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        Point pixel = ToPixel(e.Location);
        bool inside = new Rectangle(0, 0, MonoBitmap.Width, MonoBitmap.Height).Contains(pixel);
        PixelHovered?.Invoke(this, inside ? pixel : null);

        if (IsDrawing)
        {
            ContinueStroke(pixel);
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        PixelHovered?.Invoke(this, null);
    }

    /// <inheritdoc />
    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button == _strokeButton)
        {
            CompleteStroke();
        }
    }

    /// <summary>Finishes the stroke if the mouse is lost, e.g. because another window opens.</summary>
    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (!Capture)
        {
            CompleteStroke();
        }
    }

    /// <summary>
    /// Updates the shown image for the current mouse position.
    /// Lines and shapes are redrawn from the original image each time, freehand strokes add to the last one.
    /// </summary>
    private void ContinueStroke(Point pixel)
    {
        bool on = _strokeButton == MouseButtons.Left && Tool != EditorTool.Eraser;
        switch (Tool)
        {
            case EditorTool.Pen:
            case EditorTool.Eraser:
                // Connect to the last point, because fast movements skip pixels.
                Bitmap = BitmapOperations.DrawLine(Bitmap!, _anchor.X, _anchor.Y, pixel.X, pixel.Y, PenSize, on);
                _anchor = pixel;
                break;

            case EditorTool.Line:
                Bitmap = BitmapOperations.DrawLine(
                    _strokeSource, _anchor.X, _anchor.Y, pixel.X, pixel.Y, PenSize, on);
                break;

            case EditorTool.Rectangle:
                Bitmap = BitmapOperations.DrawRectangle(
                    _strokeSource, _anchor.X, _anchor.Y, pixel.X, pixel.Y, PenSize, on);
                break;

            case EditorTool.Circle:
                // The outline follows the mouse: the radius is its distance from the center.
                int radius = (int)Math.Round(double.Hypot(pixel.X - _anchor.X, pixel.Y - _anchor.Y));
                Bitmap = BitmapOperations.DrawCircle(_strokeSource, _anchor.X, _anchor.Y, radius, PenSize, on);
                break;
        }
    }

    /// <summary>Ends the current stroke, if any, and hands the result over to the owner.</summary>
    private void CompleteStroke()
    {
        if (IsDrawing)
        {
            _strokeButton = MouseButtons.None;
            StrokeCompleted?.Invoke(this, EventArgs.Empty);
        }
    }
}
