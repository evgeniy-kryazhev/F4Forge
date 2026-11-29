namespace F4Forge.Actors;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::ActorValueOwner</c>.</summary>
public sealed class ActorValueOwner : CommonLibObject
{
    internal ActorValueOwner(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static ActorValueOwner? FromHandle(nint address) => address == 0 ? null : new ActorValueOwner(address);

    /// <summary><c>RE::ActorValueOwner::GetActorValue(const RE::ActorValueInfo&amp;) const</c></summary>
    public float GetActorValue(ActorValueInfo info)
    {
        ArgumentNullException.ThrowIfNull(info);

        return Bindings.ActorValueOwner.GetActorValue(Handle, info.Handle);
    }

    /// <summary><c>RE::ActorValueOwner::GetBaseActorValue(const RE::ActorValueInfo&amp;) const</c></summary>
    public float GetBaseActorValue(ActorValueInfo info)
    {
        ArgumentNullException.ThrowIfNull(info);

        return Bindings.ActorValueOwner.GetBaseActorValue(Handle, info.Handle);
    }

    /// <summary><c>RE::ActorValueOwner::GetIsPlayerOwner() const</c></summary>
    public bool GetIsPlayerOwner() =>
        Bindings.ActorValueOwner.GetIsPlayerOwner(Handle);

    /// <summary><c>RE::ActorValueOwner::GetModifier(RE::ACTOR_VALUE_MODIFIER, const RE::ActorValueInfo&amp;) const</c></summary>
    public float GetModifier(int modifier, ActorValueInfo info)
    {
        ArgumentNullException.ThrowIfNull(info);

        return Bindings.ActorValueOwner.GetModifier(Handle, modifier, info.Handle);
    }

    /// <summary><c>RE::ActorValueOwner::GetPermanentActorValue(const RE::ActorValueInfo&amp;) const</c></summary>
    public float GetPermanentActorValue(ActorValueInfo info)
    {
        ArgumentNullException.ThrowIfNull(info);

        return Bindings.ActorValueOwner.GetPermanentActorValue(Handle, info.Handle);
    }

    /// <summary><c>RE::ActorValueOwner::ModActorValue(RE::ACTOR_VALUE_MODIFIER, const RE::ActorValueInfo&amp;, float)</c></summary>
    public void ModActorValue(int modifier, ActorValueInfo info, float delta)
    {
        ArgumentNullException.ThrowIfNull(info);

        Bindings.ActorValueOwner.ModActorValue(Handle, modifier, info.Handle, delta);
    }

    /// <summary><c>RE::ActorValueOwner::ModBaseActorValue(const RE::ActorValueInfo&amp;, float)</c></summary>
    public void ModBaseActorValue(ActorValueInfo info, float delta)
    {
        ArgumentNullException.ThrowIfNull(info);

        Bindings.ActorValueOwner.ModBaseActorValue(Handle, info.Handle, delta);
    }

    /// <summary><c>RE::ActorValueOwner::RestoreActorValue(const RE::ActorValueInfo&amp;, float)</c></summary>
    public void RestoreActorValue(ActorValueInfo info, float amount)
    {
        ArgumentNullException.ThrowIfNull(info);

        Bindings.ActorValueOwner.RestoreActorValue(Handle, info.Handle, amount);
    }

    /// <summary><c>RE::ActorValueOwner::SetActorValue(const RE::ActorValueInfo&amp;, float)</c></summary>
    public void SetActorValue(ActorValueInfo info, float @value)
    {
        ArgumentNullException.ThrowIfNull(info);

        Bindings.ActorValueOwner.SetActorValue(Handle, info.Handle, @value);
    }

    /// <summary><c>RE::ActorValueOwner::SetBaseActorValue(const RE::ActorValueInfo&amp;, float)</c></summary>
    public void SetBaseActorValue(ActorValueInfo info, float @value)
    {
        ArgumentNullException.ThrowIfNull(info);

        Bindings.ActorValueOwner.SetBaseActorValue(Handle, info.Handle, @value);
    }
}
