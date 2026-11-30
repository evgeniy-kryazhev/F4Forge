namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Resources;

/// <summary>Typed view of <c>RE::BSScript::IStackCallbackSaveInterface</c>.</summary>
public sealed class BSScriptIStackCallbackSaveInterface : CommonLibObject
{
    internal BSScriptIStackCallbackSaveInterface(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptIStackCallbackSaveInterface? FromHandle(nint address) => address == 0 ? null : new BSScriptIStackCallbackSaveInterface(address);

    /// <summary><c>RE::BSScript::IStackCallbackSaveInterface::LoadStackCallback(const RE::BSStorage&amp;, bool &amp;, RE::BSTSmartPointer&lt;RE::BSScript::IStackCallbackFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public unsafe bool LoadStackCallback(BSStorage buffer, ref bool arg1, nint callback)
    {
        ArgumentNullException.ThrowIfNull(buffer);

        fixed (bool* arg1Pointer = &arg1)
        {
            return Bindings.BSScriptIStackCallbackSaveInterface.LoadStackCallback(Handle, buffer.Handle, (nint)arg1Pointer, callback);
        }
    }

    /// <summary><c>RE::BSScript::IStackCallbackSaveInterface::SaveStackCallback(RE::BSStorage&amp;, const RE::BSTSmartPointer&lt;RE::BSScript::IStackCallbackFunctor, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;) const</c></summary>
    public bool SaveStackCallback(BSStorage buffer, nint callback)
    {
        ArgumentNullException.ThrowIfNull(buffer);

        return Bindings.BSScriptIStackCallbackSaveInterface.SaveStackCallback(Handle, buffer.Handle, callback);
    }
}
