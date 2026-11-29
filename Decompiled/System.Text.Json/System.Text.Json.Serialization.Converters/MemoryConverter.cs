namespace System.Text.Json.Serialization.Converters;

internal sealed class MemoryConverter<T> : JsonCollectionConverter<Memory<T>, T>
{
	internal override bool CanHaveMetadata => false;

	public override bool HandleNull => false;

	internal sealed override bool IsConvertibleCollection => false;

	internal override bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, scoped ref ReadStack state, out Memory<T> value)
	{
		value = default;
		return false;
	}

	protected override void Add(in T value, ref ReadStack state)
	{
	}

	protected override void CreateCollection(ref Utf8JsonReader reader, scoped ref ReadStack state, JsonSerializerOptions options)
	{
	}

	protected override void ConvertCollection(ref ReadStack state, JsonSerializerOptions options)
	{
	}

	protected override bool OnWriteResume(Utf8JsonWriter writer, Memory<T> value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}
}
