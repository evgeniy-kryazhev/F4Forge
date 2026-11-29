namespace F4Forge.Game;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::GamePlayFormulas</c>.</summary>
public static class GamePlayFormulas
{
    /// <summary><c>RE::GamePlayFormulas::CalcSprintingActionPoints(float, float, float)</c></summary>
    public static float CalcSprintingActionPoints(float equippedWeight, float elapsedTime, float endurance) =>
        Bindings.GamePlayFormulas.CalcSprintingActionPoints(equippedWeight, elapsedTime, endurance);

    /// <summary><c>RE::GamePlayFormulas::CalculateItemHealthDamageBonus(float)</c></summary>
    public static float CalculateItemHealthDamageBonus(float itemHealth) =>
        Bindings.GamePlayFormulas.CalculateItemHealthDamageBonus(itemHealth);

    /// <summary><c>RE::GamePlayFormulas::CanHackGateCheck(RE::LOCK_LEVEL)</c></summary>
    public static bool CanHackGateCheck(int lockLevel) =>
        Bindings.GamePlayFormulas.CanHackGateCheck(lockLevel);

    /// <summary><c>RE::GamePlayFormulas::CanPickLockGateCheck(RE::LOCK_LEVEL)</c></summary>
    public static bool CanPickLockGateCheck(int lockLevel) =>
        Bindings.GamePlayFormulas.CanPickLockGateCheck(lockLevel);

    /// <summary><c>RE::GamePlayFormulas::GetExperienceReward(RE::GamePlayFormulas::ExperienceActivity, RE::DifficultyLevel, float)</c></summary>
    public static float GetExperienceReward(int activity, int difficulty, float xpBase) =>
        Bindings.GamePlayFormulas.GetExperienceReward(activity, difficulty, xpBase);

    /// <summary><c>RE::GamePlayFormulas::GetForceLockChance(float, int)</c></summary>
    public static float GetForceLockChance(float playerPerception, int lockLevel) =>
        Bindings.GamePlayFormulas.GetForceLockChance(playerPerception, lockLevel);

    /// <summary><c>RE::GamePlayFormulas::GetHackingWordCount(float)</c></summary>
    public static float GetHackingWordCount(float playerIntelligence) =>
        Bindings.GamePlayFormulas.GetHackingWordCount(playerIntelligence);

    /// <summary><c>RE::GamePlayFormulas::GetLockXPReward(RE::LOCK_LEVEL)</c></summary>
    public static float GetLockXPReward(int lockLevel) =>
        Bindings.GamePlayFormulas.GetLockXPReward(lockLevel);
}
