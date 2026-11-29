namespace System.Text.Json.Serialization.Metadata;

internal abstract class JsonParameterInfo
{
	public JsonConverter EffectiveConverter => null;

	public object DefaultValue { get; private protected set; }

	public bool IgnoreNullTokensOnRead { get; }

	public JsonSerializerOptions Options { get; }

	public byte[] NameAsUtf8Bytes { get; }

	public JsonNumberHandling? NumberHandling { get; }

	public int Position { get; }

	public JsonTypeInfo JsonTypeInfo => null;

	public Type ParameterType { get; }

	public bool ShouldDeserialize { get; }

	public JsonPropertyInfo MatchingProperty { get; }

	public JsonParameterInfo(JsonParameterInfoValues parameterInfoValues, JsonPropertyInfo matchingProperty)
	{
	}
}
internal sealed class JsonParameterInfo<T> : JsonParameterInfo
{
	public new JsonConverter<T> EffectiveConverter => null;

	public new JsonPropertyInfo<T> MatchingProperty { get; }

	public new T DefaultValue { get; }

	public JsonParameterInfo(JsonParameterInfoValues parameterInfoValues, JsonPropertyInfo<T> matchingPropertyInfo)
		: base(null, null)
	{
	}
}
