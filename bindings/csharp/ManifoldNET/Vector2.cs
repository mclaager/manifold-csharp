namespace ManifoldNET;

/// <summary>
/// Initializes a new instance of <see cref="Vector2"/>.
/// </summary>
/// <param name="x"></param>
/// <param name="y"></param>
public struct Vector2(double x, double y)
{
    /// <summary>
    /// X value.
    /// </summary>
    public double x = x;

    /// <summary>
    /// Y value.
    /// </summary>
    public double y = y;

    /// <inheritdoc/>
    public readonly override string ToString() => $"{nameof(Vector2)}:{{x:{x}, y:{y}}}";
}
