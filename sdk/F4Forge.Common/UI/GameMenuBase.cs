namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::GameMenuBase</c>.</summary>
public sealed class GameMenuBase : CommonLibObject
{
    internal GameMenuBase(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static GameMenuBase? FromHandle(nint address) => address == 0 ? null : new GameMenuBase(address);

    /// <summary>Views the same native address as its primary IMenu base subobject.</summary>
    public IMenu AsIMenu() => ShareLifetime(new IMenu(Handle));

    /// <summary>Views the same native address as its primary SWFToCodeFunctionHandler base subobject.</summary>
    public SWFToCodeFunctionHandler AsSWFToCodeFunctionHandler() => ShareLifetime(new SWFToCodeFunctionHandler(Handle));

    /// <summary><c>RE::GameMenuBase::AppendShaderFXInfos(RE::BSTArray&lt;RE::UIShaderFXInfo, RE::BSTAlignedHeapArrayAllocator&lt;16&gt;::Allocator&gt; &amp;, RE::BSTArray&lt;RE::UIShaderFXInfo, RE::BSTAlignedHeapArrayAllocator&lt;16&gt;::Allocator&gt; &amp;) const</c></summary>
    public void AppendShaderFXInfos(nint colorFXInfos, nint backgroundFXInfos) =>
        Bindings.GameMenuBase.AppendShaderFXInfos(Handle, colorFXInfos, backgroundFXInfos);

    /// <summary><c>RE::GameMenuBase::CacheShaderFXQuadsForRenderer_Impl()</c></summary>
    public bool CacheShaderFXQuadsForRendererImpl() =>
        Bindings.GameMenuBase.CacheShaderFXQuadsForRendererImpl(Handle);

    /// <summary><c>RE::GameMenuBase::GameMenuBase()</c></summary>
    public static OwnedValue<GameMenuBase> Create()
    {
        var result = Bindings.GameMenuBase.Create();
        return OwnedValue<GameMenuBase>.Create(result, static address => new GameMenuBase(address));
    }

    /// <summary><c>RE::GameMenuBase::OnAddedToMenuStack()</c></summary>
    public void OnAddedToMenuStack() =>
        Bindings.GameMenuBase.OnAddedToMenuStack(Handle);

    /// <summary><c>RE::GameMenuBase::OnMenuDisplayStateChanged()</c></summary>
    public void OnMenuDisplayStateChanged() =>
        Bindings.GameMenuBase.OnMenuDisplayStateChanged(Handle);

    /// <summary><c>RE::GameMenuBase::OnRemovedFromMenuStack()</c></summary>
    public void OnRemovedFromMenuStack() =>
        Bindings.GameMenuBase.OnRemovedFromMenuStack(Handle);

    /// <summary><c>RE::GameMenuBase::SetIsTopButtonBar(bool)</c></summary>
    public void SetIsTopButtonBar(bool isTopButtonBar) =>
        Bindings.GameMenuBase.SetIsTopButtonBar(Handle, isTopButtonBar);

    /// <summary><c>RE::GameMenuBase::SetUpButtonBar(RE::BSGFxShaderFXTarget&amp;, const char *, RE::HUDColorTypes)</c></summary>
    public void SetUpButtonBar(BSGFxShaderFXTarget parentObject, nint buttonBarPath, int colorType)
    {
        ArgumentNullException.ThrowIfNull(parentObject);

        Bindings.GameMenuBase.SetUpButtonBar(Handle, parentObject.Handle, buttonBarPath, colorType);
    }

    /// <summary><c>RE::GameMenuBase::SetViewportRect(const RE::NiRect&lt;float&gt; &amp;)</c></summary>
    public void SetViewportRect(NiRectOfFloat viewportRect)
    {
        ArgumentNullException.ThrowIfNull(viewportRect);

        Bindings.GameMenuBase.SetViewportRect(Handle, viewportRect.Handle);
    }

    /// <summary><c>RE::GameMenuBase::TransferCachedShaderFXQuadsForRenderer(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public void TransferCachedShaderFXQuadsForRenderer(DetailBSFixedStringOfCharAndFalse rendererName)
    {
        ArgumentNullException.ThrowIfNull(rendererName);

        Bindings.GameMenuBase.TransferCachedShaderFXQuadsForRenderer(Handle, rendererName.Handle);
    }
}
