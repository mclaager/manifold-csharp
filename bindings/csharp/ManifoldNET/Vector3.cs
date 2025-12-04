namespace ManifoldNET;

/// <summary>
/// Initializes a new instance of <see cref="Vector3"/>.
/// </summary>
/// <param name="x"></param>
/// <param name="y"></param>
/// <param name="z"></param>
public struct Vector3(double x, double y, double z)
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
    /// Z value.
    /// </summary>
    public double z = z;

    /// <inheritdoc/>
    public readonly override string ToString() => $"{nameof(Vector3)}:{{x:{x}, y:{y}, z:{z}}}";
}
