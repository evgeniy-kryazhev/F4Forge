namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.SaveGames;

/// <summary>Typed view of <c>RE::BSTempEffect</c>.</summary>
public sealed class BSTempEffect : CommonLibObject
{
    internal BSTempEffect(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSTempEffect? FromHandle(nint address) => address == 0 ? null : new BSTempEffect(address);

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::BSTempEffect::Attach()</c></summary>
    public void Attach() =>
        Bindings.BSTempEffect.Attach(Handle);

    /// <summary><c>RE::BSTempEffect::Detach()</c></summary>
    public void Detach() =>
        Bindings.BSTempEffect.Detach(Handle);

    /// <summary><c>RE::BSTempEffect::FinishLoadGame(RE::BGSLoadGameBuffer*)</c></summary>
    public void FinishLoadGame(BGSLoadGameBuffer? buf) =>
        Bindings.BSTempEffect.FinishLoadGame(Handle, buf?.Handle ?? 0);

    /// <summary><c>RE::BSTempEffect::Get3D() const</c></summary>
    public NiAVObject? Get3D()
    {
        var result = Bindings.BSTempEffect.Get3D(Handle);
        return ShareLifetime(NiAVObject.FromHandle(result));
    }

    /// <summary><c>RE::BSTempEffect::GetClearWhenCellIsUnloaded() const</c></summary>
    public bool GetClearWhenCellIsUnloaded() =>
        Bindings.BSTempEffect.GetClearWhenCellIsUnloaded(Handle);

    /// <summary><c>RE::BSTempEffect::GetManagerHandlesSaveLoad() const</c></summary>
    public bool GetManagerHandlesSaveLoad() =>
        Bindings.BSTempEffect.GetManagerHandlesSaveLoad(Handle);

    /// <summary><c>RE::BSTempEffect::GetStackable() const</c></summary>
    public bool GetStackable() =>
        Bindings.BSTempEffect.GetStackable(Handle);

    /// <summary><c>RE::BSTempEffect::GetStackableMatch(RE::BSTempEffect*) const</c></summary>
    public bool GetStackableMatch(BSTempEffect? effect) =>
        Bindings.BSTempEffect.GetStackableMatch(Handle, effect?.Handle ?? 0);

    /// <summary><c>RE::BSTempEffect::GetType() const</c></summary>
    public int GetNativeType() =>
        Bindings.BSTempEffect.GetType(Handle);

    /// <summary><c>RE::BSTempEffect::HandleDeferredDeleteImpl()</c></summary>
    public void HandleDeferredDeleteImpl() =>
        Bindings.BSTempEffect.HandleDeferredDeleteImpl(Handle);

    /// <summary><c>RE::BSTempEffect::Initialize()</c></summary>
    public void Initialize() =>
        Bindings.BSTempEffect.Initialize(Handle);

    /// <summary><c>RE::BSTempEffect::IsInterfaceEffect() const</c></summary>
    public bool IsInterfaceEffect() =>
        Bindings.BSTempEffect.IsInterfaceEffect(Handle);

    /// <summary><c>RE::BSTempEffect::LoadGame(RE::BGSLoadGameBuffer*)</c></summary>
    public void LoadGame(BGSLoadGameBuffer? buf) =>
        Bindings.BSTempEffect.LoadGame(Handle, buf?.Handle ?? 0);

    /// <summary><c>RE::BSTempEffect::Pop()</c></summary>
    public void Pop() =>
        Bindings.BSTempEffect.Pop(Handle);

    /// <summary><c>RE::BSTempEffect::Push()</c></summary>
    public void Push() =>
        Bindings.BSTempEffect.Push(Handle);

    /// <summary><c>RE::BSTempEffect::SaveGame(RE::BGSSaveGameBuffer*)</c></summary>
    public void SaveGame(BGSSaveGameBuffer? buf) =>
        Bindings.BSTempEffect.SaveGame(Handle, buf?.Handle ?? 0);

    /// <summary><c>RE::BSTempEffect::SetInterfaceEffect(bool)</c></summary>
    public void SetInterfaceEffect(bool set) =>
        Bindings.BSTempEffect.SetInterfaceEffect(Handle, set);

    /// <summary><c>RE::BSTempEffect::Update(float)</c></summary>
    public bool Update(float arg1) =>
        Bindings.BSTempEffect.Update(Handle, arg1);
}
