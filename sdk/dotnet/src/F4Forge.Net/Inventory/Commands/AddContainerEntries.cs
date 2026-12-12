using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Inventory.Commands;

/// <summary>Adds several entries to the default contents of a base form in one engine call. An item
/// that already has an entry gets the count added to it.</summary>
/// <param name="Container">A container or actor base form. References are rejected: the edit applies to
/// every reference that uses the base form.</param>
/// <param name="Entries">One to <see cref="MaxEntries"/> entries, each naming a distinct item.</param>
/// <remarks>The change is kept in memory only: it is not saved, and it affects inventories the engine
/// builds afterwards, such as when a container resets.</remarks>
public sealed record AddContainerEntries(Form Container, IReadOnlyList<NewContainerEntry> Entries) : FormOperation(Container), ICommand<bool>
{
    /// <summary>The largest number of entries accepted in one call.</summary>
    public const int MaxEntries = 256;

    /// <inheritdoc />
    public override string MethodName => "inventory.add_container_entries";

    /// <inheritdoc />
    public override object Arguments => new
    {
        Container.FormId,
        Container.Session,
        Entries = Entries.Select(entry => new { ItemFormId = entry.Item.FormId, entry.Count }).ToArray()
    };

    /// <inheritdoc />
    public override void Validate(IMessageChannel messages)
    {
        base.Validate(messages);
        ArgumentNullException.ThrowIfNull(Entries);
        if (Entries.Count is 0 or > MaxEntries)
        {
            throw new ArgumentOutOfRangeException(nameof(Entries), Entries.Count, $"Pass 1 to {MaxEntries} entries.");
        }
        var items = new HashSet<uint>();
        foreach (var entry in Entries)
        {
            ArgumentNullException.ThrowIfNull(entry, nameof(Entries));
            ArgumentNullException.ThrowIfNull(entry.Item, nameof(Entries));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(entry.Count, nameof(Entries));
            if (!ReferenceEquals(entry.Item.Messages, messages) || entry.Item.Session != Container.Session)
            {
                throw new ArgumentException("Each item must belong to the container's game session and plugin scope.", nameof(Entries));
            }
            if (!items.Add(entry.Item.FormId))
            {
                throw new ArgumentException("Each item may appear only once.", nameof(Entries));
            }
        }
    }
}
