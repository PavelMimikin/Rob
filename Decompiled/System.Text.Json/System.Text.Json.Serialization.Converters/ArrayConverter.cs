namespace System.Text.Json.Serialization.Converters;

internal sealed class ArrayConverter<TCollection, TElement> : IEnumerableDefaultConverter<TElement[], TElement>
{
	internal override bool CanHaveMetadata => false;

	internal override bool SupportsCreateObjectDelegate => false;

	internal sealed override bool IsConvertibleCollection => false;

	protected override void Add(in TElement value, ref ReadStack state)
	{
	}

	protected override void CreateCollection(ref Utf8JsonReader reader, scoped ref ReadStack state, JsonSerializerOptions options)
	{
	}

	protected override void ConvertCollection(ref ReadStack state, JsonSerializerOptions options)
	{
	}

	protected override bool OnWriteResume(Utf8JsonWriter writer, TElement[] array, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}
}
