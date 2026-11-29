using System.Collections.Generic;

namespace System.Text.Json.Serialization.Converters;

internal class ImmutableDictionaryOfTKeyTValueConverter<TDictionary, TKey, TValue> : DictionaryDefaultConverter<TDictionary, TKey, TValue> where TDictionary : IReadOnlyDictionary<TKey, TValue>
{
	internal sealed override bool CanHaveMetadata => false;

	internal override bool SupportsCreateObjectDelegate => false;

	internal sealed override bool IsConvertibleCollection => false;

	protected sealed override void Add(TKey key, in TValue value, JsonSerializerOptions options, ref ReadStack state)
	{
	}

	protected sealed override void CreateCollection(ref Utf8JsonReader reader, scoped ref ReadStack state)
	{
	}

	protected sealed override void ConvertCollection(ref ReadStack state, JsonSerializerOptions options)
	{
	}
}
