namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::IStackCallbackFunctor</c>.</summary>
public sealed class BSScriptIStackCallbackFunctor : CommonLibObject
{
    internal BSScriptIStackCallbackFunctor(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptIStackCallbackFunctor? FromHandle(nint address) => address == 0 ? null : new BSScriptIStackCallbackFunctor(address);

    /// <summary><c>RE::BSScript::IStackCallbackFunctor::CallCanceled()</c></summary>
    public void CallCanceled() =>
        Bindings.BSScriptIStackCallbackFunctor.CallCanceled(Handle);

    /// <summary><c>RE::BSScript::IStackCallbackFunctor::CallQueued()</c></summary>
    public void CallQueued() =>
        Bindings.BSScriptIStackCallbackFunctor.CallQueued(Handle);

    /// <summary><c>RE::BSScript::IStackCallbackFunctor::CanSave()</c></summary>
    public bool CanSave() =>
        Bindings.BSScriptIStackCallbackFunctor.CanSave(Handle);

    /// <summary><c>RE::BSScript::IStackCallbackFunctor::EndMultiDispatch()</c></summary>
    public void EndMultiDispatch() =>
        Bindings.BSScriptIStackCallbackFunctor.EndMultiDispatch(Handle);

    /// <summary><c>RE::BSScript::IStackCallbackFunctor::StartMultiDispatch()</c></summary>
    public void StartMultiDispatch() =>
        Bindings.BSScriptIStackCallbackFunctor.StartMultiDispatch(Handle);

    /// <summary><c>RE::BSScript::IStackCallbackFunctor::operator()(RE::BSScript::Variable)</c></summary>
    public void OperatorCall(BSScriptVariable arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        Bindings.BSScriptIStackCallbackFunctor.OperatorCall(Handle, arg0.Handle);
    }
}
