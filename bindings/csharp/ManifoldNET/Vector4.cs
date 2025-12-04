namespace ManifoldNET;

/// <summary>
/// Initializes a new instance of <see cref="Vector3"/>.
/// </summary>
/// <param name="x"></param>
/// <param name="y"></param>
/// <param name="z"></param>
/// <param name="w"></param>
public struct Vector4(double x, double y, double z, double w)
{
    /// <summary>
    /// X value.
    /// </summary>
    public double x = x;

    /// <summary>
    /// Y value.
    /// </summary>
    public double y = y;

    /// <summary>
    /// Z Value.
    /// </summary>
    public double z = z;

    /// <summary>
    /// W value.
    /// </summary>
    public double w = w;

    /// <inheritdoc/>
    public readonly override string ToString()
    {
        return $"{nameof(Vector4)}:{{x:{x}, y:{y}, z:{z}, w:{w}}}";
    }
}
