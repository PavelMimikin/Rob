using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Serialization.Converters;

internal sealed class CastingConverter<T> : JsonConverter<T>
{
	private readonly JsonConverter _sourceConverter;

	internal override Type KeyType => null;

	internal override Type ElementType => null;

	internal override JsonConverter NullableElementConverter => null;

	public override bool HandleNull { get; }

	internal override bool SupportsCreateObjectDelegate => false;

	internal override JsonConverter SourceConverterForCastingConverter => null;

	internal CastingConverter(JsonConverter sourceConverter)
	{
	}

	public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return default;
	}

	public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
	{
	}

	internal override bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, scoped ref ReadStack state, out T value)
	{
		value = default;
		return false;
	}

	internal override bool OnTryWrite(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}

	public override T ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return default;
	}

	internal override T ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return default;
	}

	public override void WriteAsPropertyName(Utf8JsonWriter writer, [DisallowNull] T value, JsonSerializerOptions options)
	{
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, T value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}

	internal override T ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options)
	{
		return default;
	}

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, T value, JsonNumberHandling handling)
	{
	}
}
