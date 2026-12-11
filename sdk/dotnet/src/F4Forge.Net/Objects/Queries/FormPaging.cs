namespace F4Forge.Net.Objects.Queries;

/// <summary>Shared limits of paged form queries.</summary>
public static class FormPaging
{
    /// <summary>Items returned when a query does not set a limit.</summary>
    public const int DefaultLimit = 100;

    /// <summary>The largest page the native host returns.</summary>
    public const int MaxLimit = 256;

    internal static void Validate(int offset, int limit)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(limit, MaxLimit);
    }
}
