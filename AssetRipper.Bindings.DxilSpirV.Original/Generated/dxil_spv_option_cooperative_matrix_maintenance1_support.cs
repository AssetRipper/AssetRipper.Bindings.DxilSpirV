namespace AssetRipper.Bindings.DxilSpirV;

public partial struct dxil_spv_option_cooperative_matrix_maintenance1_support
{
    public dxil_spv_option_base @base;

    [NativeTypeName("dxil_spv_bool")]
    public byte reductions;

    [NativeTypeName("dxil_spv_bool")]
    public byte conversions;

    [NativeTypeName("dxil_spv_bool")]
    public byte per_element_operations;

    [NativeTypeName("dxil_spv_bool")]
    public byte get_coordinate;
}
