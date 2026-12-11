using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects;

/// <summary>Executes paged form lookups and wraps each item in the plugin's scope.</summary>
public static class FormPageExtensions
{
    /// <summary>Reads one page and creates a typed form for each item.</summary>
    /// <typeparam name="TForm">The form type inferred from the query contract.</typeparam>
    /// <param name="messages">The plugin-owned message channel.</param>
    /// <param name="query">The paged query and its wire arguments.</param>
    /// <returns>Typed forms and the offset of the next page.</returns>
    /// <exception cref="InvalidCastException">An item does not match <typeparamref name="TForm"/>.</exception>
    public static FormPage<TForm> QueryPage<TForm>(this IMessageChannel messages, IFormPageQuery<TForm> query)
        where TForm : Form, IFormType<TForm>
    {
        var page = messages.Query(query);
        var items = page.Items.Select(snapshot => new Form(messages, snapshot).As<TForm>()).ToArray();
        return new FormPage<TForm>(items, page.NextOffset);
    }
}
