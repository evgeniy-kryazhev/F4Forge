namespace F4Forge.Runtime;

using F4Forge.Bridge;

/// <summary>Virtual tables in the running Fallout 4 module.</summary>
public static class VTables
{
    /// <summary>Gets a borrowed virtual table address using the current game's Address Library.</summary>
    /// <param name="name">The case-sensitive symbol in RE::VTABLE, for example <c>Actor</c>.</param>
    /// <param name="tableIndex">Zero selects the primary table. Subsequent indices select additional tables.</param>
    /// <exception cref="ArgumentException">The name or index does not identify a catalogued table.</exception>
    public static nint GetAddress(string name, int tableIndex = 0)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        if (name.Contains('\0'))
        {
            throw new ArgumentException("A virtual table name cannot contain a null character.", nameof(name));
        }
        return NativeVTables.GetAddress(name, tableIndex);
    }
}
