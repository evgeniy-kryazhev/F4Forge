namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Resources;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::REFREventCallbacks::IEventCallback</c>.</summary>
public sealed class REFREventCallbacksIEventCallback : CommonLibObject
{
    internal REFREventCallbacksIEventCallback(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static REFREventCallbacksIEventCallback? FromHandle(nint address) => address == 0 ? null : new REFREventCallbacksIEventCallback(address);

    /// <summary><c>RE::REFREventCallbacks::IEventCallback::GetType()</c></summary>
    public DetailBSFixedStringOfCharAndFalse? GetNativeType()
    {
        var result = Bindings.REFREventCallbacksIEventCallback.GetType(Handle);
        return ShareLifetime(DetailBSFixedStringOfCharAndFalse.FromHandle(result));
    }

    /// <summary><c>RE::REFREventCallbacks::IEventCallback::Load(const RE::BSStorage&amp;)</c></summary>
    public bool Load(BSStorage storage)
    {
        ArgumentNullException.ThrowIfNull(storage);

        return Bindings.REFREventCallbacksIEventCallback.Load(Handle, storage.Handle);
    }

    /// <summary><c>RE::REFREventCallbacks::IEventCallback::Save(RE::BSStorage&amp;)</c></summary>
    public bool Save(BSStorage storage)
    {
        ArgumentNullException.ThrowIfNull(storage);

        return Bindings.REFREventCallbacksIEventCallback.Save(Handle, storage.Handle);
    }

    /// <summary><c>RE::REFREventCallbacks::IEventCallback::operator()()</c></summary>
    public void OperatorCall() =>
        Bindings.REFREventCallbacksIEventCallback.OperatorCall(Handle);
}
