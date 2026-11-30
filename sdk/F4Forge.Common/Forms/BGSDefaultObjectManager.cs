namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSDefaultObjectManager</c>.</summary>
public sealed class BGSDefaultObjectManager : CommonLibObject, IGameForm<BGSDefaultObjectManager>
{
    internal BGSDefaultObjectManager(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSDefaultObjectManager? FromHandle(nint address) => address == 0 ? null : new BGSDefaultObjectManager(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x6E;

    /// <summary><c>RE::BGSDefaultObjectManager::GetDefaultObject(RE::DEFAULT_OBJECT) const</c></summary>
    public TESForm? GetDefaultObject(int obj)
    {
        var result = Bindings.BGSDefaultObjectManager.GetDefaultObject(Handle, obj);
        return ShareLifetime(TESForm.FromHandle(result));
    }

    /// <summary><c>RE::BGSDefaultObjectManager::GetSingleton()</c></summary>
    public static BGSDefaultObjectManager? GetSingleton()
    {
        var result = Bindings.BGSDefaultObjectManager.GetSingleton();
        return BGSDefaultObjectManager.FromHandle(result);
    }
}
