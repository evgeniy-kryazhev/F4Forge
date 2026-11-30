namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::DefaultObjectFormFactory</c>.</summary>
public sealed class DefaultObjectFormFactory : CommonLibObject
{
    internal DefaultObjectFormFactory(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static DefaultObjectFormFactory? FromHandle(nint address) => address == 0 ? null : new DefaultObjectFormFactory(address);

    /// <summary>Views the same native address as its primary IFormFactory base subobject.</summary>
    public IFormFactory AsIFormFactory() => ShareLifetime(new IFormFactory(Handle));

    /// <summary><c>RE::DefaultObjectFormFactory::Create(const char *, RE::ENUM_FORM_ID)</c></summary>
    public static BGSDefaultObject? Create(nint name, int formType)
    {
        var result = Bindings.DefaultObjectFormFactory.CreateOverloadb286e48f9f3f79e1(name, formType);
        return BGSDefaultObject.FromHandle(result);
    }

    /// <summary><c>RE::DefaultObjectFormFactory::Create(const char *, const char *, RE::ENUM_FORM_ID)</c></summary>
    public static BGSDefaultObject? Create(nint name, nint description, int formType)
    {
        var result = Bindings.DefaultObjectFormFactory.CreateOverload5602d16dd52390cc(name, description, formType);
        return BGSDefaultObject.FromHandle(result);
    }

    /// <summary><c>RE::DefaultObjectFormFactory::DoCreate()</c></summary>
    public TESForm? DoCreate()
    {
        var result = Bindings.DefaultObjectFormFactory.DoCreate(Handle);
        return ShareLifetime(TESForm.FromHandle(result));
    }

    /// <summary><c>RE::DefaultObjectFormFactory::GetFormID() const</c></summary>
    public int GetFormID() =>
        Bindings.DefaultObjectFormFactory.GetFormID(Handle);

    /// <summary><c>RE::DefaultObjectFormFactory::GetFormName() const</c></summary>
    public nint GetFormName() =>
        Bindings.DefaultObjectFormFactory.GetFormName(Handle);

    /// <summary><c>RE::DefaultObjectFormFactory::GetObjectCategory() const</c></summary>
    public int GetObjectCategory() =>
        Bindings.DefaultObjectFormFactory.GetObjectCategory(Handle);

    /// <summary><c>RE::DefaultObjectFormFactory::GetObjectName() const</c></summary>
    public nint GetObjectName() =>
        Bindings.DefaultObjectFormFactory.GetObjectName(Handle);

    /// <summary><c>RE::DefaultObjectFormFactory::GetObjectType() const</c></summary>
    public int GetObjectType() =>
        Bindings.DefaultObjectFormFactory.GetObjectType(Handle);
}
