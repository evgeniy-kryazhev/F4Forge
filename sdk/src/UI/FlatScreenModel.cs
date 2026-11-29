namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::FlatScreenModel</c>.</summary>
public sealed class FlatScreenModel : CommonLibObject
{
    internal FlatScreenModel(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static FlatScreenModel? FromHandle(nint address) => address == 0 ? null : new FlatScreenModel(address);

    /// <summary><c>RE::FlatScreenModel::GetSingleton()</c></summary>
    public static FlatScreenModel? GetSingleton()
    {
        var result = Bindings.FlatScreenModel.GetSingleton();
        return FlatScreenModel.FromHandle(result);
    }
}
