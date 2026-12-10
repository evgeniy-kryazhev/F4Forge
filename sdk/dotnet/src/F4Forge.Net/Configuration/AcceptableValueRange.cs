namespace F4Forge.Configuration;

/// <summary>Accepts values within an inclusive range.</summary>
/// <typeparam name="T">The comparable value type.</typeparam>
public sealed class AcceptableValueRange<T> : AcceptableValueBase where T : struct, IComparable<T>
{
    /// <summary>Creates an inclusive validation range.</summary>
    /// <param name="minimum">The smallest allowed value.</param>
    /// <param name="maximum">The largest allowed value.</param>
    public AcceptableValueRange(T minimum, T maximum) : base(typeof(T))
    {
        if (IsNaN(minimum) || IsNaN(maximum) || minimum.CompareTo(maximum) > 0)
        {
            throw new ArgumentException("The range must have ordered, non-NaN bounds.", nameof(maximum));
        }
        Minimum = minimum;
        Maximum = maximum;
    }

    /// <summary>Gets the inclusive lower bound.</summary>
    public T Minimum { get; }

    /// <summary>Gets the inclusive upper bound.</summary>
    public T Maximum { get; }

    /// <inheritdoc />
    public override bool IsValid(object? value) =>
        value is T candidate && !IsNaN(candidate) && candidate.CompareTo(Minimum) >= 0 && candidate.CompareTo(Maximum) <= 0;

    /// <inheritdoc />
    public override string GetDescription() => $"Range: {ConfigValue.Format(Minimum)} - {ConfigValue.Format(Maximum)}";

    private static bool IsNaN(T value) => value is float single && float.IsNaN(single) ||
        value is double number && double.IsNaN(number);
}
