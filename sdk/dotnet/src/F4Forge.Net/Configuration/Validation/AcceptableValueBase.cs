namespace F4Forge.Configuration;

/// <summary>Defines a rule for values of one configuration type.</summary>
/// <remarks>Validators must be thread-safe and free of side effects. A watcher can validate values on a worker thread.</remarks>
public abstract class AcceptableValueBase
{
    /// <summary>Creates a validator for a single setting type.</summary>
    /// <param name="valueType">The exact type the validator accepts.</param>
    protected AcceptableValueBase(Type valueType)
    {
        ArgumentNullException.ThrowIfNull(valueType);
        ValueType = valueType;
    }

    /// <summary>Gets the setting type the rule applies to.</summary>
    public Type ValueType { get; }

    /// <summary>Checks a value without modifying it.</summary>
    /// <param name="value">The value whose declared type is <see cref="ValueType"/>.</param>
    /// <returns>Whether the value is allowed.</returns>
    public abstract bool IsValid(object? value);

    /// <summary>Describes the rule for configuration comments and diagnostics.</summary>
    /// <returns>A human-readable description of the constraint.</returns>
    public abstract string GetDescription();
}
