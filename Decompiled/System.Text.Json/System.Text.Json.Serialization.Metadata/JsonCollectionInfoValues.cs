using System.ComponentModel;

namespace System.Text.Json.Serialization.Metadata;

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class JsonCollectionInfoValues<TCollection>
{
	public Func<TCollection>? ObjectCreator { get; set; }

	public JsonTypeInfo? KeyInfo { get; }

	public JsonTypeInfo ElementInfo { get; }

	public JsonNumberHandling NumberHandling { get; }

	public Action<Utf8JsonWriter, TCollection>? SerializeHandler { get; set; }
}
