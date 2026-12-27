namespace BitmapConverter.Core;

/// <summary>
/// Thrown if a file has no usable image. The reason is shown to the user and therefore given as
/// a function, so that it still follows a later change of the language.
/// </summary>
/// <param name="reason">Returns the reason in the current language.</param>
public sealed class BitmapFormatException(Func<string> reason) : Exception
{
    /// <summary>Returns the reason in the current language.</summary>
    public Func<string> Reason { get; } = reason;

    /// <inheritdoc />
    public override string Message => Reason();
}
