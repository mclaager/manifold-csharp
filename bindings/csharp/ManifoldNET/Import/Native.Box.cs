namespace ManifoldNET.Import;

internal static unsafe partial class Native
{
    private const string DllName = "manifoldc.dll";

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_box(
        IntPtr mem,
        double x1,
        double y1,
        double z1,
        double x2,
        double y2,
        double z2
    );

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern Vector3 manifold_box_min(IntPtr b);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern Vector3 manifold_box_max(IntPtr b);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern Vector3 manifold_box_dimensions(IntPtr b);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern Vector3 manifold_box_center(IntPtr b);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern double manifold_box_scale(IntPtr b);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int manifold_box_contains_pt(IntPtr b, double a, double y, double z);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int manifold_box_contains_box(IntPtr a, IntPtr b);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void manifold_box_include_pt(IntPtr b, double x, double y, double z);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_box_union(IntPtr mem, IntPtr a, IntPtr b);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_box_transform(
        IntPtr mem,
        IntPtr b,
        double x1,
        double y1,
        double z1,
        double x2,
        double y2,
        double z2,
        double x3,
        double y3,
        double z3,
        double x4,
        double y4,
        double z4
    );

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_box_translate(
        IntPtr mem,
        IntPtr b,
        double x,
        double y,
        double z
    );

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_box_mul(IntPtr mem, IntPtr b, double x, double y, double z);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int manifold_box_does_overlap_pt(IntPtr b, double x, double y, double z);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int manifold_box_does_overlap_box(IntPtr a, IntPtr b);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int manifold_box_is_finite(IntPtr b);
}
