using System.Collections.Generic;

namespace System.Text.Json.Serialization.Converters
{
	internal abstract class DictionaryDefaultConverter<TDictionary, TKey, TValue> : JsonDictionaryConverter<TDictionary, TKey, TValue> where TDictionary : IEnumerable<KeyValuePair<TKey, TValue>>
	{
		internal override bool CanHaveMetadata
		{
			get
			{
				return false;
			}
		}

		protected internal override bool OnWriteResume(Utf8JsonWriter writer, TDictionary value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}
	}
}
