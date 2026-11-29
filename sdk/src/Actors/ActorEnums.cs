namespace F4Forge.Actors;

/// <summary>Life states accepted by the engine.</summary>
public enum ActorLifeState
{
    /// <summary>Alive.</summary>
    Alive = 0,
    /// <summary>Dying.</summary>
    Dying = 1,
    /// <summary>Dead.</summary>
    Dead = 2,
    /// <summary>Unconscious.</summary>
    Unconscious = 3,
    /// <summary>Reanimate.</summary>
    Reanimate = 4,
    /// <summary>Recycle.</summary>
    Recycle = 5,
    /// <summary>Restrained.</summary>
    Restrained = 6,
    /// <summary>Essential Down.</summary>
    EssentialDown = 7,
    /// <summary>Bleedout.</summary>
    Bleedout = 8,
}

/// <summary>Sex reported by the actor.</summary>
public enum ActorSex : uint
{
    /// <summary>Male.</summary>
    Male = 0,
    /// <summary>Female.</summary>
    Female = 1,
    /// <summary>None.</summary>
    None = uint.MaxValue,
}

/// <summary>Weapon states used by an actor.</summary>
public enum GunState
{
    /// <summary>Drawn.</summary>
    Drawn = 0,
    /// <summary>Relaxed.</summary>
    Relaxed = 1,
    /// <summary>Blocked.</summary>
    Blocked = 2,
    /// <summary>Alert.</summary>
    Alert = 3,
    /// <summary>Reloading.</summary>
    Reloading = 4,
    /// <summary>Throwing.</summary>
    Throwing = 5,
    /// <summary>Sighted.</summary>
    Sighted = 6,
    /// <summary>Fire.</summary>
    Fire = 7,
    /// <summary>Fire Sighted.</summary>
    FireSighted = 8,
}

/// <summary>Target locations used for line-of-sight calculations.</summary>
public enum SightLocation
{
    /// <summary>None.</summary>
    None = 0,
    /// <summary>Eye.</summary>
    Eye = 1,
    /// <summary>Head.</summary>
    Head = 2,
    /// <summary>Torso.</summary>
    Torso = 3,
    /// <summary>Feet.</summary>
    Feet = 4,
}

/// <summary>Fallout 4 difficulty settings.</summary>
public enum PlayerDifficulty
{
    /// <summary>Very Easy.</summary>
    VeryEasy = 0,
    /// <summary>Easy.</summary>
    Easy = 1,
    /// <summary>Normal.</summary>
    Normal = 2,
    /// <summary>Hard.</summary>
    Hard = 3,
    /// <summary>Very Hard.</summary>
    VeryHard = 4,
    /// <summary>Survival.</summary>
    Survival = 5,
    /// <summary>True Survival.</summary>
    TrueSurvival = 6,
}

/// <summary>Parts affected by a 3D reset.</summary>
[Flags]
public enum ActorModelFlags
{
    /// <summary>Model.</summary>
    Model = 1 << 0,
    /// <summary>Skin.</summary>
    Skin = 1 << 1,
    /// <summary>Head.</summary>
    Head = 1 << 2,
    /// <summary>Face.</summary>
    Face = 1 << 3,
    /// <summary>Scale.</summary>
    Scale = 1 << 4,
    /// <summary>Skeleton.</summary>
    Skeleton = 1 << 5,
    /// <summary>Initialize Default.</summary>
    InitializeDefault = 1 << 6,
    /// <summary>Sky Cell Skin.</summary>
    SkyCellSkin = 1 << 7,
    /// <summary>Havok.</summary>
    Havok = 1 << 8,
    /// <summary>Dont Add Outfit.</summary>
    DontAddOutfit = 1 << 9,
    /// <summary>Keep Head.</summary>
    KeepHead = 1 << 10,
    /// <summary>Dismemberment.</summary>
    Dismemberment = 1 << 11,
}
