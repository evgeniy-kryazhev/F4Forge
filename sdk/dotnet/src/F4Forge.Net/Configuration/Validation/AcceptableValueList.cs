namespace F4Forge.Configuration;

/// <summary>Accepts values equal to one of the specified options.</summary>
/// <typeparam name="T">The setting type.</typeparam>
public sealed class AcceptableValueList<T> : AcceptableValueBase
{
    /// <summary>Creates a rule from a nonempty list of allowed values.</summary>
    /// <param name="values">The allowed values, copied in the supplied order.</param>
    public AcceptableValueList(params T[] values) : base(typeof(T))
    {
        ArgumentNullException.ThrowIfNull(values);
        if (values.Length == 0)
        {
            throw new ArgumentException("Supply at least one allowed value.", nameof(values));
        }
        Values = Array.AsReadOnly((T[])values.Clone());
    }

    /// <summary>Gets the allowed values in their supplied order.</summary>
    public IReadOnlyList<T> Values { get; }

    /// <inheritdoc />
    public override bool IsValid(object? value) => (value is T || value is null && default(T) is null) &&
        Values.Contains((T)value!, EqualityComparer<T>.Default);

    /// <inheritdoc />
    public override string GetDescription() => $"Allowed: {string.Join(", ", Values.Select(value => ConfigValue.Format(value)))}";
}
