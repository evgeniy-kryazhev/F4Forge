namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ActorValue</c>.</summary>
public sealed class ActorValue : CommonLibObject
{
    internal ActorValue(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ActorValue? FromHandle(nint address) => address == 0 ? null : new ActorValue(address);

    /// <summary><c>RE::ActorValue::GetSingleton()</c></summary>
    public static ActorValue? GetSingleton()
    {
        var result = Bindings.ActorValue.GetSingleton();
        return ActorValue.FromHandle(result);
    }
}
