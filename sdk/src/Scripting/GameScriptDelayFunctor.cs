namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Resources;

/// <summary>Typed view of <c>RE::GameScript::DelayFunctor</c>.</summary>
public sealed class GameScriptDelayFunctor : CommonLibObject
{
    internal GameScriptDelayFunctor(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static GameScriptDelayFunctor? FromHandle(nint address) => address == 0 ? null : new GameScriptDelayFunctor(address);

    /// <summary><c>RE::GameScript::DelayFunctor::GetType() const</c></summary>
    public int GetNativeType() =>
        Bindings.GameScriptDelayFunctor.GetType(Handle);

    /// <summary><c>RE::GameScript::DelayFunctor::IsLatent() const</c></summary>
    public bool IsLatent() =>
        Bindings.GameScriptDelayFunctor.IsLatent(Handle);

    /// <summary><c>RE::GameScript::DelayFunctor::LoadImpl(const RE::BSStorage&amp;, unsigned int, bool &amp;)</c></summary>
    public unsafe bool LoadImpl(BSStorage storage, uint scriptSaveVersion, ref bool dataValid)
    {
        ArgumentNullException.ThrowIfNull(storage);

        fixed (bool* dataValidPointer = &dataValid)
        {
            return Bindings.GameScriptDelayFunctor.LoadImpl(Handle, storage.Handle, scriptSaveVersion, (nint)dataValidPointer);
        }
    }

    /// <summary><c>RE::GameScript::DelayFunctor::SaveImpl(RE::BSStorage&amp;) const</c></summary>
    public bool SaveImpl(BSStorage storage)
    {
        ArgumentNullException.ThrowIfNull(storage);

        return Bindings.GameScriptDelayFunctor.SaveImpl(Handle, storage.Handle);
    }

    /// <summary><c>RE::GameScript::DelayFunctor::WantsRequeue() const</c></summary>
    public bool WantsRequeue() =>
        Bindings.GameScriptDelayFunctor.WantsRequeue(Handle);

    /// <summary><c>RE::GameScript::DelayFunctor::operator delete(void *)</c></summary>
    public static void OperatorDelete(nint ptr) =>
        Bindings.GameScriptDelayFunctor.OperatorDeleteOverload5c988437f80867b9(ptr);

    /// <summary><c>RE::GameScript::DelayFunctor::operator delete(void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteOverload83c5ff9e3347bd16(nint ptr, ulong arg1) =>
        Bindings.GameScriptDelayFunctor.OperatorDeleteOverload83c5ff9e3347bd16(ptr, arg1);

    /// <summary><c>RE::GameScript::DelayFunctor::operator delete(void *, unsigned long long)</c></summary>
    public static void OperatorDeleteOverloadad70ee8a04a40754(nint ptr, ulong arg1) =>
        Bindings.GameScriptDelayFunctor.OperatorDeleteOverloadad70ee8a04a40754(ptr, arg1);

    /// <summary><c>RE::GameScript::DelayFunctor::operator delete(void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDelete(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.GameScriptDelayFunctor.OperatorDeleteOverloadb1b58b655f6aa1eb(ptr, arg1, arg2);

    /// <summary><c>RE::GameScript::DelayFunctor::operator delete(void *, void *)</c></summary>
    public static void OperatorDelete(nint arg0, nint arg1) =>
        Bindings.GameScriptDelayFunctor.OperatorDeleteOverloadec22f09529be996d(arg0, arg1);

    /// <summary><c>RE::GameScript::DelayFunctor::operator delete[](void *)</c></summary>
    public static void OperatorDeleteArray(nint ptr) =>
        Bindings.GameScriptDelayFunctor.OperatorDeleteArrayOverload78262b910606a151(ptr);

    /// <summary><c>RE::GameScript::DelayFunctor::operator delete[](void *, std::align_val_t)</c></summary>
    public static void OperatorDeleteArrayOverload72765b310972357e(nint ptr, ulong arg1) =>
        Bindings.GameScriptDelayFunctor.OperatorDeleteArrayOverload72765b310972357e(ptr, arg1);

    /// <summary><c>RE::GameScript::DelayFunctor::operator delete[](void *, unsigned long long)</c></summary>
    public static void OperatorDeleteArrayOverload5bf4310ee74ef4cc(nint ptr, ulong arg1) =>
        Bindings.GameScriptDelayFunctor.OperatorDeleteArrayOverload5bf4310ee74ef4cc(ptr, arg1);

    /// <summary><c>RE::GameScript::DelayFunctor::operator delete[](void *, unsigned long long, std::align_val_t)</c></summary>
    public static void OperatorDeleteArray(nint ptr, ulong arg1, ulong arg2) =>
        Bindings.GameScriptDelayFunctor.OperatorDeleteArrayOverload1472d2a04967e7d3(ptr, arg1, arg2);

    /// <summary><c>RE::GameScript::DelayFunctor::operator delete[](void *, void *)</c></summary>
    public static void OperatorDeleteArray(nint arg0, nint arg1) =>
        Bindings.GameScriptDelayFunctor.OperatorDeleteArrayOverload8ca324ce644b8f05(arg0, arg1);

    /// <summary><c>RE::GameScript::DelayFunctor::operator new(unsigned long long)</c></summary>
    public static nint OperatorNew(ulong count) =>
        Bindings.GameScriptDelayFunctor.OperatorNewOverloadda3cde1c32756a27(count);

    /// <summary><c>RE::GameScript::DelayFunctor::operator new(unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewOverload6d13c1bf732048c(ulong count, ulong alignment) =>
        Bindings.GameScriptDelayFunctor.OperatorNewOverload6d13c1bf732048c(count, alignment);

    /// <summary><c>RE::GameScript::DelayFunctor::operator new(unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.GameScriptDelayFunctor.OperatorNewOverloadbd1172d7e98c1628(arg0, arg1, ptr);

    /// <summary><c>RE::GameScript::DelayFunctor::operator new(unsigned long long, void *)</c></summary>
    public static nint OperatorNew(ulong arg0, nint ptr) =>
        Bindings.GameScriptDelayFunctor.OperatorNewOverload3387a0586c9bd887(arg0, ptr);

    /// <summary><c>RE::GameScript::DelayFunctor::operator new[](unsigned long long)</c></summary>
    public static nint OperatorNewArray(ulong count) =>
        Bindings.GameScriptDelayFunctor.OperatorNewArrayOverload1b68602be1332fa7(count);

    /// <summary><c>RE::GameScript::DelayFunctor::operator new[](unsigned long long, std::align_val_t)</c></summary>
    public static nint OperatorNewArray(ulong count, ulong alignment) =>
        Bindings.GameScriptDelayFunctor.OperatorNewArrayOverloadbea5ceece0a3860c(count, alignment);

    /// <summary><c>RE::GameScript::DelayFunctor::operator new[](unsigned long long, std::align_val_t, void *)</c></summary>
    public static nint OperatorNewArrayOverload3b930c7b71cc7a8(ulong arg0, ulong arg1, nint ptr) =>
        Bindings.GameScriptDelayFunctor.OperatorNewArrayOverload3b930c7b71cc7a8(arg0, arg1, ptr);

    /// <summary><c>RE::GameScript::DelayFunctor::operator new[](unsigned long long, void *)</c></summary>
    public static nint OperatorNewArray(ulong arg0, nint ptr) =>
        Bindings.GameScriptDelayFunctor.OperatorNewArrayOverloadbf65eb4330a94e07(arg0, ptr);

    /// <summary><c>RE::GameScript::DelayFunctor::operator()()</c></summary>
    public OwnedValue<BSScriptVariable> OperatorCall()
    {
        var result = Bindings.GameScriptDelayFunctor.OperatorCall(Handle);
        return OwnedValue<BSScriptVariable>.Create(result, static address => new BSScriptVariable(address));
    }
}
