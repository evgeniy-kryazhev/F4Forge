namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::IClientVM</c>.</summary>
public sealed class BSScriptIClientVM : CommonLibObject
{
    internal BSScriptIClientVM(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptIClientVM? FromHandle(nint address) => address == 0 ? null : new BSScriptIClientVM(address);

    /// <summary><c>RE::BSScript::IClientVM::IsVMFrozen() const</c></summary>
    public bool IsVMFrozen() =>
        Bindings.BSScriptIClientVM.IsVMFrozen(Handle);

    /// <summary><c>RE::BSScript::IClientVM::PreSave()</c></summary>
    public void PreSave() =>
        Bindings.BSScriptIClientVM.PreSave(Handle);
}
