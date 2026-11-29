using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization;

internal abstract class JsonSerializerContext : IJsonTypeInfoResolver, IBuiltInJsonTypeInfoResolver
{
	private JsonSerializerOptions _options;

	public JsonSerializerOptions Options => null;

	protected abstract JsonSerializerOptions? GeneratedSerializerOptions { get; }

	internal void AssociateWithOptions(JsonSerializerOptions options)
	{
	}

	bool IBuiltInJsonTypeInfoResolver.IsCompatibleWithOptions(JsonSerializerOptions options)
	{
		return false;
	}

	protected JsonSerializerContext(JsonSerializerOptions? options)
	{
	}

	public abstract JsonTypeInfo GetTypeInfo(Type type);

	JsonTypeInfo IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
	{
		return null;
	}
}
