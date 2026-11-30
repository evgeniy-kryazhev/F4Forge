namespace F4Forge.Combat;

using F4Forge.Bridge;

/// <summary>Combat notifications delivered on the publishing thread.</summary>
public static partial class CombatEvents
{
    private static readonly Bridge.NamedEvent<Events.BeamProjectileImpactEvent> BeamProjectileImpactEventHandlers =
        new(Events.BeamProjectileImpactEvent.Name);

    /// <summary>Raised for <c>BeamProjectileImpactEvent</c>.</summary>
    /// <remarks>Attach each live source with <see cref="BeamProjectile.ObserveBeamProjectileImpactEvent"/>.</remarks>
    public static event EventHandler<Events.BeamProjectileImpactEvent> OnBeamProjectileImpact
    {
        add => BeamProjectileImpactEventHandlers.Add(value);
        remove => BeamProjectileImpactEventHandlers.Remove(value);
    }
}
