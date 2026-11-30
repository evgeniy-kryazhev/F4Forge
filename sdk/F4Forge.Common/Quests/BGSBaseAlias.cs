namespace F4Forge.Quests;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BGSBaseAlias</c>.</summary>
public sealed class BGSBaseAlias : CommonLibObject
{
    internal BGSBaseAlias(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSBaseAlias? FromHandle(nint address) => address == 0 ? null : new BGSBaseAlias(address);

    /// <summary><c>RE::BGSBaseAlias::ClearExternalQuest()</c></summary>
    public void ClearExternalQuest() =>
        Bindings.BGSBaseAlias.ClearExternalQuest(Handle);

    /// <summary><c>RE::BGSBaseAlias::GetLinkedAlias() const</c></summary>
    public BGSBaseAlias? GetLinkedAlias()
    {
        var result = Bindings.BGSBaseAlias.GetLinkedAlias(Handle);
        return ShareLifetime(BGSBaseAlias.FromHandle(result));
    }

    /// <summary><c>RE::BGSBaseAlias::InitItem()</c></summary>
    public void InitItem() =>
        Bindings.BGSBaseAlias.InitItem(Handle);

    /// <summary><c>RE::BGSBaseAlias::IsQuestObject() const</c></summary>
    public bool IsQuestObject() =>
        Bindings.BGSBaseAlias.IsQuestObject(Handle);

    /// <summary><c>RE::BGSBaseAlias::Load()</c></summary>
    public bool Load() =>
        Bindings.BGSBaseAlias.Load(Handle);

    /// <summary><c>RE::BGSBaseAlias::QExternalQuest() const</c></summary>
    public TESQuest? QExternalQuest()
    {
        var result = Bindings.BGSBaseAlias.QExternalQuest(Handle);
        return ShareLifetime(TESQuest.FromHandle(result));
    }

    /// <summary><c>RE::BGSBaseAlias::QType() const</c></summary>
    public DetailBSFixedStringOfCharAndFalse QType()
    {
        var result = Bindings.BGSBaseAlias.QType(Handle);
        return ShareLifetime(new DetailBSFixedStringOfCharAndFalse(result));
    }

    /// <summary><c>RE::BGSBaseAlias::UpdateFromExternalAlias() const</c></summary>
    public void UpdateFromExternalAlias() =>
        Bindings.BGSBaseAlias.UpdateFromExternalAlias(Handle);
}
