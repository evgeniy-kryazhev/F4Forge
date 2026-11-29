namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;
using F4Forge.Input;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::Inventory3DManager</c>.</summary>
public sealed class Inventory3DManager : CommonLibObject
{
    internal Inventory3DManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static Inventory3DManager? FromHandle(nint address) => address == 0 ? null : new Inventory3DManager(address);

    /// <summary>Views the same native address as its primary BSInputEventUser base subobject.</summary>
    public BSInputEventUser AsBSInputEventUser() => ShareLifetime(new BSInputEventUser(Handle));

    /// <summary><c>RE::Inventory3DManager::Begin3D()</c></summary>
    public void Begin3D() =>
        Bindings.Inventory3DManager.Begin3D(Handle);

    /// <summary><c>RE::Inventory3DManager::ClearModel()</c></summary>
    public void ClearModel() =>
        Bindings.Inventory3DManager.ClearModel(Handle);

    /// <summary><c>RE::Inventory3DManager::DisableRendering(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public void DisableRendering(DetailBSFixedStringOfCharAndFalse userID)
    {
        ArgumentNullException.ThrowIfNull(userID);

        Bindings.Inventory3DManager.DisableRendering(Handle, userID.Handle);
    }

    /// <summary><c>RE::Inventory3DManager::EnableRendering(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public void EnableRendering(DetailBSFixedStringOfCharAndFalse userID)
    {
        ArgumentNullException.ThrowIfNull(userID);

        Bindings.Inventory3DManager.EnableRendering(Handle, userID.Handle);
    }

    /// <summary><c>RE::Inventory3DManager::End3D()</c></summary>
    public void End3D() =>
        Bindings.Inventory3DManager.End3D(Handle);

    /// <summary><c>RE::Inventory3DManager::SetModelScale(float)</c></summary>
    public void SetModelScale(float scale) =>
        Bindings.Inventory3DManager.SetModelScale(Handle, scale);

    /// <summary><c>RE::Inventory3DManager::SetModelScreenPosition(const RE::NiPoint3&amp;, bool)</c></summary>
    public void SetModelScreenPosition(NiPoint3 position, bool screenCoords)
    {
        ArgumentNullException.ThrowIfNull(position);

        Bindings.Inventory3DManager.SetModelScreenPosition(Handle, position.Handle, screenCoords);
    }
}
