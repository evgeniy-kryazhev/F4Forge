namespace F4Forge.Dialogue;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;

/// <summary>Typed view of <c>RE::BGSScene</c>.</summary>
public sealed class BGSScene : CommonLibObject, IGameForm<BGSScene>
{
    internal BGSScene(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSScene? FromHandle(nint address) => address == 0 ? null : new BGSScene(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x7E;

    /// <summary><c>RE::BGSScene::ResetAllSceneActions()</c></summary>
    public void ResetAllSceneActions() =>
        Bindings.BGSScene.ResetAllSceneActions(Handle);

    /// <summary><c>RE::BGSScene::SetSceneActive(bool)</c></summary>
    public void SetSceneActive(bool abFlag) =>
        Bindings.BGSScene.SetSceneActive(Handle, abFlag);
}
