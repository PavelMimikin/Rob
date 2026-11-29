using System.Collections;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization.Converters;

internal sealed class IDictionaryConverter<TDictionary> : JsonDictionaryConverter<TDictionary, string, object> where TDictionary : IDictionary
{
	internal override bool CanPopulate => false;

	protected override void Add(string key, in object value, JsonSerializerOptions options, ref ReadStack state)
	{
	}

	protected override void CreateCollection(ref Utf8JsonReader reader, scoped ref ReadStack state)
	{
	}

	protected internal override bool OnWriteResume(Utf8JsonWriter writer, TDictionary value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}

	internal override void ConfigureJsonTypeInfo(JsonTypeInfo jsonTypeInfo, JsonSerializerOptions options)
	{
	}
}
