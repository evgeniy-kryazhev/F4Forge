namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::IFormFactory</c>.</summary>
public sealed class IFormFactory : CommonLibObject
{
    internal IFormFactory(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static IFormFactory? FromHandle(nint address) => address == 0 ? null : new IFormFactory(address);

    /// <summary><c>RE::IFormFactory::DoCreate()</c></summary>
    public TESForm? DoCreate()
    {
        var result = Bindings.IFormFactory.DoCreate(Handle);
        return ShareLifetime(TESForm.FromHandle(result));
    }

    /// <summary><c>RE::IFormFactory::GetFormFactories()</c></summary>
    public static NativeValue GetFormFactories() =>
        Bindings.IFormFactory.GetFormFactories();

    /// <summary><c>RE::IFormFactory::GetFormID() const</c></summary>
    public int GetFormID() =>
        Bindings.IFormFactory.GetFormID(Handle);

    /// <summary><c>RE::IFormFactory::GetFormName() const</c></summary>
    public nint GetFormName() =>
        Bindings.IFormFactory.GetFormName(Handle);

    /// <summary><c>RE::IFormFactory::GetObjectCategory() const</c></summary>
    public int GetObjectCategory() =>
        Bindings.IFormFactory.GetObjectCategory(Handle);

    /// <summary><c>RE::IFormFactory::GetObjectName() const</c></summary>
    public nint GetObjectName() =>
        Bindings.IFormFactory.GetObjectName(Handle);

    /// <summary><c>RE::IFormFactory::GetObjectType() const</c></summary>
    public int GetObjectType() =>
        Bindings.IFormFactory.GetObjectType(Handle);

    /// <summary><c>RE::IFormFactory::GetPropertyBridge() const</c></summary>
    public nint GetPropertyBridge() =>
        Bindings.IFormFactory.GetPropertyBridge(Handle);
}
