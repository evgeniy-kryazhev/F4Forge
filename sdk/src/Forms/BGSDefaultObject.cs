namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSDefaultObject</c>.</summary>
public sealed class BGSDefaultObject : CommonLibObject, IGameForm<BGSDefaultObject>
{
    internal BGSDefaultObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSDefaultObject? FromHandle(nint address) => address == 0 ? null : new BGSDefaultObject(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x6F;

    /// <summary><c>RE::BGSDefaultObject::BGSDefaultObject(const char *, RE::ENUM_FORM_ID, const char *)</c></summary>
    public static OwnedValue<BGSDefaultObject> Create(nint name, int formType, nint description)
    {
        var result = Bindings.BGSDefaultObject.Create(name, formType, description);
        return OwnedValue<BGSDefaultObject>.Create(result, static address => new BGSDefaultObject(address));
    }

    /// <summary><c>RE::BGSDefaultObject::GetSingleton()</c></summary>
    public static nint GetSingleton() =>
        Bindings.BGSDefaultObject.GetSingleton();
}
