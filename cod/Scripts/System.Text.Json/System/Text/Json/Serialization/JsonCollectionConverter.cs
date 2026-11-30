using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization
{
	internal abstract class JsonCollectionConverter<TCollection, TElement> : JsonResumableConverter<TCollection>
	{
		internal override bool SupportsCreateObjectDelegate
		{
			get
			{
				return false;
			}
		}

		internal override Type ElementType
		{
			get
			{
				return null;
			}
		}

		protected sealed override ConverterStrategy GetDefaultConverterStrategy()
		{
			return ConverterStrategy.None;
		}

		protected abstract void Add([In][IsReadOnly] ref TElement value, ref ReadStack state);

		protected virtual void CreateCollection(ref Utf8JsonReader reader, [ScopedRef] ref ReadStack state, JsonSerializerOptions options)
		{
		}

		protected virtual void ConvertCollection(ref ReadStack state, JsonSerializerOptions options)
		{
		}

		protected static JsonConverter<TElement> GetElementConverter(JsonTypeInfo elementTypeInfo)
		{
			return null;
		}

		protected static JsonConverter<TElement> GetElementConverter(ref WriteStack state)
		{
			return null;
		}

		internal override bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, [ScopedRef] ref ReadStack state, [MaybeNullWhen(false)] out TCollection value)
		{
			value = default(TCollection);
			return false;
		}

		internal override bool OnTryWrite(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}

		protected abstract bool OnWriteResume(Utf8JsonWriter writer, TCollection value, JsonSerializerOptions options, ref WriteStack state);
	}
}
