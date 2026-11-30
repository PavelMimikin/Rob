using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization
{
	internal abstract class JsonDictionaryConverter<TDictionary> : JsonResumableConverter<TDictionary>
	{
		internal override bool SupportsCreateObjectDelegate
		{
			get
			{
				return false;
			}
		}

		protected sealed override ConverterStrategy GetDefaultConverterStrategy()
		{
			return ConverterStrategy.None;
		}

		protected internal abstract bool OnWriteResume(Utf8JsonWriter writer, TDictionary dictionary, JsonSerializerOptions options, ref WriteStack state);
	}
	internal abstract class JsonDictionaryConverter<TDictionary, TKey, TValue> : JsonDictionaryConverter<TDictionary>
	{
		protected JsonConverter<TKey> _keyConverter;

		protected JsonConverter<TValue> _valueConverter;

		internal override Type ElementType
		{
			get
			{
				return null;
			}
		}

		internal override Type KeyType
		{
			get
			{
				return null;
			}
		}

		protected abstract void Add(TKey key, [In][IsReadOnly] ref TValue value, JsonSerializerOptions options, ref ReadStack state);

		protected virtual void ConvertCollection(ref ReadStack state, JsonSerializerOptions options)
		{
		}

		protected virtual void CreateCollection(ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state)
		{
		}

		protected static JsonConverter<T> GetConverter<T>(JsonTypeInfo typeInfo)
		{
			return null;
		}

		internal sealed override bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, [ScopedRef] ref ReadStack state, [MaybeNullWhen(false)] out TDictionary value)
		{
			value = default(TDictionary);
			return false;
		}

		internal sealed override bool OnTryWrite(Utf8JsonWriter writer, TDictionary dictionary, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}
	}
}
