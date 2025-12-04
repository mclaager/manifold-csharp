namespace ManifoldNET.Import;

internal static unsafe partial class Native
{
    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_rect(IntPtr mem, double x1, double y1, double x2, double y2);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern Vector2 manifold_rect_min(IntPtr r);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern Vector2 manifold_rect_max(IntPtr r);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern Vector2 manifold_rect_dimensions(IntPtr r);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern Vector2 manifold_rect_center(IntPtr r);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern double manifold_rect_scale(IntPtr r);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int manifold_rect_contains_pt(IntPtr r, double x, double y);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int manifold_rect_contains_rect(IntPtr a, IntPtr b);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern void manifold_rect_include_pt(IntPtr r, double x, double y);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_rect_union(IntPtr mem, IntPtr a, IntPtr b);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_rect_transform(
        IntPtr mem,
        IntPtr r,
        double x1,
        double y1,
        double x2,
        double y2,
        double x3,
        double y3
    );

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_rect_translate(IntPtr mem, IntPtr r, double x, double y);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_rect_mul(IntPtr mem, IntPtr r, double x, double y);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int manifold_rect_does_overlap_rect(IntPtr a, IntPtr r);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int manifold_rect_is_empty(IntPtr r);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int manifold_rect_is_finite(IntPtr r);
}
