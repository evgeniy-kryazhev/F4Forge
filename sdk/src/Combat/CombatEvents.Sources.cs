namespace F4Forge.Combat;

using F4Forge.Bridge;

public static partial class CombatEvents
{
    private static readonly Bridge.NamedEvent<SourceEvents.BGSOnPlayerFireWeaponEvent> PlayerFireWeaponHandlers =
        new(SourceEvents.BGSOnPlayerFireWeaponEvent.Name);

    /// <summary>Raised for <c>BGSOnPlayerFireWeaponEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObservePlayerFireWeapon"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BGSOnPlayerFireWeaponEvent> OnPlayerFireWeapon
    {
        add => PlayerFireWeaponHandlers.Add(value);
        remove => PlayerFireWeaponHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BGSOnPlayerFireWeaponEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObservePlayerFireWeapon(nint source) =>
        SourceEvents.BGSOnPlayerFireWeaponEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.BGSRadiationDamageEvent> RadiationDamageHandlers =
        new(SourceEvents.BGSRadiationDamageEvent.Name);

    /// <summary>Raised for <c>BGSRadiationDamageEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveRadiationDamage"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.BGSRadiationDamageEvent> OnRadiationDamage
    {
        add => RadiationDamageHandlers.Add(value);
        remove => RadiationDamageHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::BGSRadiationDamageEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveRadiationDamage(nint source) =>
        SourceEvents.BGSRadiationDamageEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.ProjectileBeginUpdateEvent> ProjectileBeginUpdateHandlers =
        new(SourceEvents.ProjectileBeginUpdateEvent.Name);

    /// <summary>Raised for <c>ProjectileBeginUpdateEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveProjectileBeginUpdate"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.ProjectileBeginUpdateEvent> OnProjectileBeginUpdate
    {
        add => ProjectileBeginUpdateHandlers.Add(value);
        remove => ProjectileBeginUpdateHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::ProjectileBeginUpdateEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveProjectileBeginUpdate(nint source) =>
        SourceEvents.ProjectileBeginUpdateEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESCombatEvent> CombatHandlers =
        new(SourceEvents.TESCombatEvent.Name);

    /// <summary>Raised for <c>TESCombatEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveCombat"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESCombatEvent> OnCombat
    {
        add => CombatHandlers.Add(value);
        remove => CombatHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESCombatEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveCombat(nint source) =>
        SourceEvents.TESCombatEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESLimbCrippleEvent> LimbCrippleHandlers =
        new(SourceEvents.TESLimbCrippleEvent.Name);

    /// <summary>Raised for <c>TESLimbCrippleEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveLimbCripple"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESLimbCrippleEvent> OnLimbCripple
    {
        add => LimbCrippleHandlers.Add(value);
        remove => LimbCrippleHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESLimbCrippleEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveLimbCripple(nint source) =>
        SourceEvents.TESLimbCrippleEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.TESTrapHitEvent> TrapHitHandlers =
        new(SourceEvents.TESTrapHitEvent.Name);

    /// <summary>Raised for <c>TESTrapHitEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveTrapHit"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.TESTrapHitEvent> OnTrapHit
    {
        add => TrapHitHandlers.Add(value);
        remove => TrapHitHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::TESTrapHitEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveTrapHit(nint source) =>
        SourceEvents.TESTrapHitEvent.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.VATSEventsModeChange> VATSModeChangeHandlers =
        new(SourceEvents.VATSEventsModeChange.Name);

    /// <summary>Raised for <c>VATSEvents::ModeChange</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveVATSModeChange"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.VATSEventsModeChange> OnVATSModeChange
    {
        add => VATSModeChangeHandlers.Add(value);
        remove => VATSModeChangeHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::VATSEvents::ModeChange&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveVATSModeChange(nint source) =>
        SourceEvents.VATSEventsModeChange.ObserveSource(source);

    private static readonly Bridge.NamedEvent<SourceEvents.WeaponFiredEvent> WeaponFiredHandlers =
        new(SourceEvents.WeaponFiredEvent.Name);

    /// <summary>Raised for <c>WeaponFiredEvent</c> on the notifying thread.</summary>
    /// <remarks>Attach each source with <see cref="ObserveWeaponFired"/>. The sender is its borrowed address.</remarks>
    public static event EventHandler<SourceEvents.WeaponFiredEvent> OnWeaponFired
    {
        add => WeaponFiredHandlers.Add(value);
        remove => WeaponFiredHandlers.Remove(value);
    }

    /// <summary>Observe a live <c>RE::BSTEventSource&lt;RE::WeaponFiredEvent&gt;</c>. Repeated registration is idempotent.</summary>
    public static void ObserveWeaponFired(nint source) =>
        SourceEvents.WeaponFiredEvent.ObserveSource(source);
}
