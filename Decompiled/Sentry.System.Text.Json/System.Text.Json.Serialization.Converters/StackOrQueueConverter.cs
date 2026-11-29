using System.Collections;

namespace System.Text.Json.Serialization.Converters;

internal class StackOrQueueConverter<TCollection> : JsonCollectionConverter<TCollection, object> where TCollection : IEnumerable
{
	internal override bool CanPopulate => false;

	protected sealed override void Add(in object value, ref ReadStack state)
	{
	}

	protected sealed override void CreateCollection(ref Utf8JsonReader reader, scoped ref ReadStack state, JsonSerializerOptions options)
	{
	}

	protected sealed override bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}
}
