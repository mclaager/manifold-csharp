namespace ManifoldNET.Import;

internal static unsafe partial class Native
{
    #region Others
    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_empty(IntPtr mem);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_copy(IntPtr mem, IntPtr m);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_tetrahedron(IntPtr mem);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate double SdfContextDelegate(double x, double y, double z, IntPtr ctx);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_level_set(
        IntPtr mem,
        MeshGL.SdfDelegate sdf,
        IntPtr bounds,
        double edge_length,
        double level,
        double tolerance
    //IntPtr ctx
    );

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_level_set_seq(
        IntPtr mem,
        MeshGL.SdfDelegate sdf,
        IntPtr bounds,
        double edge_length,
        double level,
        double tolerance
    //IntPtr ctx
    );

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_refine(IntPtr mem, IntPtr m, int refine);
    #endregion

    #region Base geometry
    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_cube(IntPtr mem, double x, double y, double z, int center);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_cylinder(
        IntPtr mem,
        double height,
        double radius_low,
        double radius_high,
        int circular_segments,
        int center
    );

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_sphere(IntPtr mem, double radius, int circular_segments);
    #endregion

    #region Feature geometry
    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_smooth(
        IntPtr mem,
        IntPtr mesh,
        ref int half_edges,
        double[] smoothness,
        int n_edges
    );

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_of_meshgl(IntPtr mem, IntPtr mesh);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_extrude(
        IntPtr mem,
        IntPtr cs,
        double height,
        int slices,
        double twist_degrees,
        double scale_x,
        double scale_y
    );

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_revolve(IntPtr mem,
        IntPtr cs,
        int circular_segments,
        double revolve_degrees);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_compose(IntPtr mem, IntPtr ms);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_decompose(IntPtr mem, IntPtr m);
    #endregion

    #region Properties
    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_get_meshgl(IntPtr mem, IntPtr m);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_as_original(IntPtr mem, IntPtr m);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int manifold_original_id(IntPtr m);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int manifold_is_empty(IntPtr m);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern ManifoldError manifold_status(IntPtr m);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern ulong manifold_num_vert(IntPtr m);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern ulong manifold_num_edge(IntPtr m);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern ulong manifold_num_tri(IntPtr m);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern int manifold_genus(IntPtr m);


    //[DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    //public static extern ManifoldProperties manifold_get_properties(IntPtr m);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern double manifold_surface_area(IntPtr m);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern double manifold_volume(IntPtr m);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_bounding_box(IntPtr mem, IntPtr m);

    //[DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    //public static extern float manifold_precision(IntPtr m);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern double manifold_epsilon(IntPtr m);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern uint manifold_reserve_ids(uint n);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void PropertiesDelegate(ref double new_prop, Vector3 position, IntPtr old_prop);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_set_properties(
        IntPtr mem,
        IntPtr m,
        int num_prop,
        Manifold.ManifoldVec3Delegate fun
    );

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_calculate_curvature(
        IntPtr mem,
        IntPtr m,
        int gaussian_idx,
        int mean_idx
    );
    #endregion

    #region Operations
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate ManifoldManifoldPair SplitDelegate(
        IntPtr mem_first,
        IntPtr mem_second,
        IntPtr a,
        IntPtr b
    );

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_boolean(
        IntPtr mem,
        IntPtr a,
        IntPtr b,
        BoolOperationType op
    );

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_batch_boolean(IntPtr mem, IntPtr ms, BoolOperationType op);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_union(IntPtr mem, IntPtr a, IntPtr b);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_difference(IntPtr mem, IntPtr a, IntPtr b);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_intersection(IntPtr mem, IntPtr a, IntPtr b);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern ManifoldManifoldPair manifold_split(
        IntPtr mem_first,
        IntPtr mem_second,
        IntPtr a,
        IntPtr b
    );

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern ManifoldManifoldPair manifold_split_by_plane(
        IntPtr mem_first,
        IntPtr mem_second,
        IntPtr m,
        double normal_x,
        double normal_y,
        double normal_z,
        double offset
    );

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_trim_by_plane(
        IntPtr mem,
        IntPtr m,
        double normal_x,
        double normal_y,
        double normal_z,
        double offset
    );

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_slice(IntPtr mem, IntPtr m, double height);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_project(IntPtr mem, IntPtr m);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_hull(IntPtr mem, IntPtr m);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_batch_hull(IntPtr mem, IntPtr ms);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_hull_pts(IntPtr mem, [In] Vector3[] ps, ulong length);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_translate(IntPtr mem, IntPtr m, double x, double y, double z);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_rotate(IntPtr mem, IntPtr m, double x, double y, double z);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_scale(IntPtr mem, IntPtr m, double x, double y, double z);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_transform(
        IntPtr mem,
        IntPtr m,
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
    public static extern IntPtr manifold_mirror(IntPtr mem, IntPtr m, double nx, double ny, double nz);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr manifold_warp(
        IntPtr mem,
        IntPtr m,
        Manifold.ManifoldVec3Delegate fun
    );
    #endregion
}
