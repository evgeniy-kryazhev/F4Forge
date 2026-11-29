namespace F4Forge.Animation;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Rendering;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::NiControllerManager</c>.</summary>
public sealed class NiControllerManager : CommonLibObject
{
    internal NiControllerManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiControllerManager? FromHandle(nint address) => address == 0 ? null : new NiControllerManager(address);

    /// <summary>Views the same native address as its primary NiTimeController base subobject.</summary>
    public NiTimeController AsNiTimeController() => ShareLifetime(new NiTimeController(Handle));

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::NiControllerManager::GetNiControllerManager(const RE::NiObjectNET*)</c></summary>
    public static NiControllerManager? GetNiControllerManager(NiObjectNET? @object)
    {
        var result = Bindings.NiControllerManager.GetNiControllerManager(@object?.Handle ?? 0);
        return NiControllerManager.FromHandle(result);
    }

    /// <summary><c>RE::NiControllerManager::GetSequenceAt(unsigned short)</c></summary>
    public NiControllerSequence? GetSequenceAt(ushort index)
    {
        var result = Bindings.NiControllerManager.GetSequenceAt(Handle, index);
        return ShareLifetime(NiControllerSequence.FromHandle(result));
    }

    /// <summary><c>RE::NiControllerManager::GetSequenceByName(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public NiControllerSequence? GetSequenceByName(DetailBSFixedStringOfCharAndFalse name)
    {
        ArgumentNullException.ThrowIfNull(name);

        var result = Bindings.NiControllerManager.GetSequenceByName(Handle, name.Handle);
        return ShareLifetime(NiControllerSequence.FromHandle(result));
    }

    /// <summary><c>RE::NiControllerManager::GetSequenceCount() const</c></summary>
    public ushort GetSequenceCount() =>
        Bindings.NiControllerManager.GetSequenceCount(Handle);
}
