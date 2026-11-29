using System.ComponentModel;
using System.Reflection;

namespace System.Text.Json.Serialization.Metadata;

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class JsonObjectInfoValues<T>
{
	public Func<T>? ObjectCreator { get; set; }

	public Func<object[], T>? ObjectWithParameterizedConstructorCreator { get; set; }

	public Func<JsonSerializerContext, JsonPropertyInfo[]>? PropertyMetadataInitializer { get; set; }

	public Func<JsonParameterInfoValues[]>? ConstructorParameterMetadataInitializer { get; set; }

	public Func<ICustomAttributeProvider>? ConstructorAttributeProviderFactory { get; set; }

	public JsonNumberHandling NumberHandling { get; }

	public Action<Utf8JsonWriter, T>? SerializeHandler { get; set; }
}
