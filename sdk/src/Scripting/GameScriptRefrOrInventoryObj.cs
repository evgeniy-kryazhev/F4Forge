namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.World;

/// <summary>Typed view of <c>RE::GameScript::RefrOrInventoryObj</c>.</summary>
public sealed class GameScriptRefrOrInventoryObj : CommonLibObject
{
    internal GameScriptRefrOrInventoryObj(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static GameScriptRefrOrInventoryObj? FromHandle(nint address) => address == 0 ? null : new GameScriptRefrOrInventoryObj(address);

    /// <summary><c>RE::GameScript::RefrOrInventoryObj::Container() const</c></summary>
    public TESObjectREFR? Container()
    {
        var result = Bindings.GameScriptRefrOrInventoryObj.Container(Handle);
        return ShareLifetime(TESObjectREFR.FromHandle(result));
    }

    /// <summary><c>RE::GameScript::RefrOrInventoryObj::Reference() const</c></summary>
    public TESObjectREFR? Reference()
    {
        var result = Bindings.GameScriptRefrOrInventoryObj.Reference(Handle);
        return ShareLifetime(TESObjectREFR.FromHandle(result));
    }

    /// <summary><c>RE::GameScript::RefrOrInventoryObj::RefrOrInventoryObj()</c></summary>
    public static OwnedValue<GameScriptRefrOrInventoryObj> Create()
    {
        var result = Bindings.GameScriptRefrOrInventoryObj.CreateOverloadfc6bed518e9d39ba();
        return OwnedValue<GameScriptRefrOrInventoryObj>.Create(result, static address => new GameScriptRefrOrInventoryObj(address));
    }

    /// <summary><c>RE::GameScript::RefrOrInventoryObj::RefrOrInventoryObj(unsigned long long)</c></summary>
    public static OwnedValue<GameScriptRefrOrInventoryObj> Create(ulong cobj)
    {
        var result = Bindings.GameScriptRefrOrInventoryObj.CreateOverload4ad031e1895bf927(cobj);
        return OwnedValue<GameScriptRefrOrInventoryObj>.Create(result, static address => new GameScriptRefrOrInventoryObj(address));
    }

    /// <summary><c>RE::GameScript::RefrOrInventoryObj::UniqueID() const</c></summary>
    public ushort UniqueID() =>
        Bindings.GameScriptRefrOrInventoryObj.UniqueID(Handle);
}
