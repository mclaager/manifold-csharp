#if MESH_EXPORT
using static ManifoldNET.Import.Native;

namespace ManifoldNET;

/// <summary>
/// PBR material properties for GLB/glTF files.
/// </summary>
public sealed class Material : ManifoldObject
{
    private double _roughness = 0.2f;
    private double _metalness = 1f;
    private Vector3 _color = new(1f, 1f, 1f);
    private double alpha = 1f;
    private int normalIdx = -1;
    private int colorIdx = -1;
    private int alphaIdx = -1;

    /// <summary>
    /// Roughness value between 0 (shiny) and 1 (matte)..
    /// </summary>
    public double Roughness
    {
        get => _roughness;
        set
        {
            _roughness = value;
            manifold_material_set_roughness(_pointer, _roughness);
        }
    }

    /// <summary>
    /// Metalness value, generally either 0 (dielectric) or 1 (metal).
    /// </summary>
    public double Metalness
    {
        get => _metalness;
        set
        {
            _metalness = value;
            manifold_material_set_metalness(_pointer, _metalness);
        }
    }

    /// <summary>
    /// Color (RGBA) multiplier to apply to the whole mesh (each value between 0 and 1).
    /// </summary>
    public Vector3 Color
    {
        get => _color;
        set
        {
            _color = value;
            manifold_material_set_color(_pointer, _color);
        }
    }

    /// <summary>
    /// Alpha multiplier to apply to the whole mesh (each value between 0 and 1).
    /// </summary>
    public double Alpha
    {
        get => alpha;
        set
        {
            alpha = value;
        }
    }

    /// <summary>
    /// Gives the property index where the first normal channel
    /// can be found. 0 indicates the first three property channels following
    /// position. A negative value does not save normals.
    /// </summary>
    public int NormalIdx
    {
        get => normalIdx;
        set
        {
            normalIdx = value;
        }
    }

    /// <summary>
    /// Gives the property index where the first color channel
    /// can be found. 0 indicates the first three property channels following
    /// position. A negative value does not save vertex colors.
    /// </summary>
    public int ColorIdx
    {
        get => colorIdx;
        set
        {
            colorIdx = value;
        }
    }

    /// <summary>
    /// Gives the property index where the alpha channel
    /// can be found. 0 indicates the first property channel following
    /// position. A negative value does not save vertex alpha.
    /// </summary>
    public int AlphaIdx
    {
        get => alphaIdx;
        set
        {
            alphaIdx = value;
        }
    }

    /// <summary>
    /// Initializes a new <see cref="Material"/> instance of <see cref="Material"/> struct.
    /// </summary>
    public Material()
        : base(manifold_material(Marshal.AllocHGlobal((int)manifold_material_size()))) { }

    ///<inheritdoc/>
    protected override void Delete(IntPtr pointer) => manifold_delete_material(pointer);
}
#else
namespace ManifoldNET;

/// <summary>
/// Represents the material properties of a 3D object.
/// </summary>
public sealed class Material
{
    /// <summary>
    /// Gets or sets the roughness of the material.
    /// Roughness affects how much light is scattered when it hits the surface.
    /// </summary>
    /// <value>
    /// The roughness value, typically ranging from 0.0 (smooth) to 1.0 (rough).
    /// </value>
    public float Roughness { get; set; } = 0.2f;

    /// <summary>
    /// Gets or sets the metalness of the material.
    /// Metalness determines whether the material behaves like a metal.
    /// </summary>
    /// <value>
    /// The metalness value, ranging from 0.0 (non-metal) to 1.0 (metal).
    /// </value>
    public float Metalness { get; set; } = 1f;

    /// <summary>
    /// Gets or sets the base color of the material.
    /// </summary>
    /// <value>
    /// A <see cref="Vector4"/> representing the RGBA color of the material.
    /// Each component should be in the range [0.0, 1.0].
    /// </value>
    public Vector4 Color { get; set; } = new(1f, 1f, 1f, 1f);

    /// <summary>
    /// Gets or sets the per-vertex colors of the material.
    /// If set, these colors will be used instead of the base color for each vertex.
    /// </summary>
    /// <value>
    /// An array of <see cref="Vector4"/> representing the RGBA colors for each vertex.
    /// Each component should be in the range [0.0, 1.0].
    /// </value>
    public Vector4[]? VertColor { get; set; }
}
#endif
