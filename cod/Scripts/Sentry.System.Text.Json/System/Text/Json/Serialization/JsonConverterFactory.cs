using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization
{
	[NullableContext(2)]
	[Nullable(0)]
	internal abstract class JsonConverterFactory : JsonConverter
	{
		internal sealed override Type KeyType
		{
			get
			{
				return null;
			}
		}

		internal sealed override Type ElementType
		{
			get
			{
				return null;
			}
		}

		public sealed override Type Type
		{
			get
			{
				return null;
			}
		}

		protected override ConverterStrategy GetDefaultConverterStrategy()
		{
			return ConverterStrategy.None;
		}

		[NullableContext(1)]
		public abstract JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options);

		internal JsonConverter GetConverterInternal(Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		internal sealed override object ReadAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		internal sealed override bool OnTryReadAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, [ScopedRef] ref ReadStack state, out object value)
		{
			value = null;
			return false;
		}

		internal sealed override bool TryReadAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, [ScopedRef] ref ReadStack state, out object value)
		{
			value = null;
			return false;
		}

		internal sealed override object ReadAsPropertyNameAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		internal sealed override object ReadAsPropertyNameCoreAsObject(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		internal sealed override object ReadNumberWithCustomHandlingAsObject(ref Utf8JsonReader reader, JsonNumberHandling handling, JsonSerializerOptions options)
		{
			return null;
		}

		internal sealed override void WriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
		{
		}

		internal sealed override bool OnTryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}

		internal sealed override bool TryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}

		internal sealed override void WriteAsPropertyNameAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
		{
		}

		internal sealed override void WriteAsPropertyNameCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
		{
		}

		internal sealed override void WriteNumberWithCustomHandlingAsObject(Utf8JsonWriter writer, object value, JsonNumberHandling handling)
		{
		}
	}
}
