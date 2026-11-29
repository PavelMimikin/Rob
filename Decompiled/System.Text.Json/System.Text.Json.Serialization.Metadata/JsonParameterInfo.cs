namespace System.Text.Json.Serialization.Metadata;

public abstract class JsonParameterInfo
{
	private readonly object DefaultValue;

	public int Position { get; }

	public Type ParameterType => null;

	public string Name { get; }

	public bool HasDefaultValue { get; }

	internal object? EffectiveDefaultValue { get; private protected set; }

	public bool IsNullable => false;

	public bool IsMemberInitializer { get; }

	internal JsonPropertyInfo MatchingProperty { get; }

	internal JsonConverter EffectiveConverter => null;

	internal bool IgnoreNullTokensOnRead => false;

	internal JsonSerializerOptions Options => null;

	internal byte[] JsonNameAsUtf8Bytes => null;

	internal JsonNumberHandling? NumberHandling => null;

	internal JsonTypeInfo JsonTypeInfo => null;

	internal bool ShouldDeserialize => false;

	internal bool IsRequiredParameter => false;

	internal JsonParameterInfo(JsonParameterInfoValues parameterInfoValues, JsonPropertyInfo matchingProperty)
	{
	}
}
internal sealed class JsonParameterInfo<T> : JsonParameterInfo
{
	public new JsonConverter<T> EffectiveConverter => null;

	public new JsonPropertyInfo<T> MatchingProperty { get; }

	public new T EffectiveDefaultValue { get; }

	public JsonParameterInfo(JsonParameterInfoValues parameterInfoValues, JsonPropertyInfo<T> matchingPropertyInfo)
		: base(null, null)
	{
	}
}
