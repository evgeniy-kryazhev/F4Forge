namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::GameUIModel</c>.</summary>
public sealed class GameUIModel : CommonLibObject
{
    internal GameUIModel(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static GameUIModel? FromHandle(nint address) => address == 0 ? null : new GameUIModel(address);

    /// <summary><c>RE::GameUIModel::GetSingleton()</c></summary>
    public static GameUIModel? GetSingleton()
    {
        var result = Bindings.GameUIModel.GetSingleton();
        return GameUIModel.FromHandle(result);
    }

    /// <summary><c>RE::GameUIModel::SetGameColors()</c></summary>
    public void SetGameColors() =>
        Bindings.GameUIModel.SetGameColors(Handle);

    /// <summary><c>RE::GameUIModel::UpdateDataModels()</c></summary>
    public void UpdateDataModels() =>
        Bindings.GameUIModel.UpdateDataModels(Handle);
}
