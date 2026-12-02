namespace AssetRipper.Bindings.DxilSpirV;

public partial struct OptionCooperativeMatrixMaintenance1Support
{
    [NativeTypeName("dxil_spv_option_base")]
    public OptionBase Base;

    [NativeTypeName("dxil_spv_bool")]
    public byte Reductions;

    [NativeTypeName("dxil_spv_bool")]
    public byte Conversions;

    [NativeTypeName("dxil_spv_bool")]
    public byte PerElementOperations;

    [NativeTypeName("dxil_spv_bool")]
    public byte GetCoordinate;
}
