namespace F4Forge.Runtime;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BSRandom</c>.</summary>
public static class BSRandom
{
    /// <summary><c>RE::BSRandom::Float(float, float)</c></summary>
    public static float Float(float min, float max) =>
        Bindings.BSRandom.Float(min, max);

    /// <summary><c>RE::BSRandom::Float0To1()</c></summary>
    public static float Float0To1() =>
        Bindings.BSRandom.Float0To1();

    /// <summary><c>RE::BSRandom::Int(int, int)</c></summary>
    public static int Int(int min, int max) =>
        Bindings.BSRandom.Int(min, max);

    /// <summary><c>RE::BSRandom::UnsignedInt(unsigned int, unsigned int)</c></summary>
    public static uint UnsignedInt(uint min, uint max) =>
        Bindings.BSRandom.UnsignedInt(min, max);
}
