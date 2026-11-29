using System.ComponentModel;

namespace System.Text.Json.Serialization.Metadata;

[EditorBrowsable(EditorBrowsableState.Never)]
internal sealed class JsonObjectInfoValues<T>
{
	public Func<T>? ObjectCreator { get; set; }

	public Func<object[], T>? ObjectWithParameterizedConstructorCreator { get; set; }

	public Func<JsonSerializerContext, JsonPropertyInfo[]>? PropertyMetadataInitializer { get; set; }

	public Func<JsonParameterInfoValues[]>? ConstructorParameterMetadataInitializer { get; set; }

	public JsonNumberHandling NumberHandling { get; set; }

	public Action<Utf8JsonWriter, T>? SerializeHandler { get; set; }
}
