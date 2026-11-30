using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class CastingConverter<T> : JsonConverter<T>
	{
		private readonly JsonConverter _sourceConverter;

		[CompilerGenerated]
		private readonly bool _003CHandleNull_003Ek__BackingField;

		internal override Type KeyType
		{
			get
			{
				return null;
			}
		}

		internal override Type ElementType
		{
			get
			{
				return null;
			}
		}

		internal override JsonConverter NullableElementConverter
		{
			get
			{
				return null;
			}
		}

		public override bool HandleNull
		{
			[CompilerGenerated]
			get
			{
				return _003CHandleNull_003Ek__BackingField;
			}
		}

		internal override bool SupportsCreateObjectDelegate
		{
			get
			{
				return false;
			}
		}

		internal override JsonConverter SourceConverterForCastingConverter
		{
			get
			{
				return null;
			}
		}

		internal CastingConverter(JsonConverter sourceConverter)
		{
		}

		public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return default(T);
		}

		public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
		{
		}

		internal override bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, [ScopedRef] ref ReadStack state, out T value)
		{
			value = default(T);
			return false;
		}

		internal override bool OnTryWrite(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}

		public override T ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return default(T);
		}

		internal override T ReadAsPropertyNameCore(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return default(T);
		}

		public override void WriteAsPropertyName(Utf8JsonWriter writer, [DisallowNull] T value, JsonSerializerOptions options)
		{
		}

		internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, T value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}

		internal override T ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options)
		{
			return default(T);
		}

		internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, T value, JsonNumberHandling handling)
		{
		}
	}
}
