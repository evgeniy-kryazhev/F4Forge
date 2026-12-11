using F4Forge.Net.Operations;

namespace F4Forge.Net.Objects;

/// <summary>Describes a paged native lookup and the form type expected for each item.</summary>
/// <typeparam name="TForm">The form type constructed from each copied description.</typeparam>
public interface IFormPageQuery<TForm> : IQuery<FormSnapshotPage> where TForm : Form, IFormType<TForm>;
