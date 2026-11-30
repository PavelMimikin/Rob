using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class NullableConverter<T> : JsonConverter<T?> where T : struct
	{
		private readonly JsonConverter<T> _elementConverter;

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
			get
			{
				return false;
			}
		}

		internal override bool CanPopulate
		{
			get
			{
				return false;
			}
		}

		internal override bool ConstructorIsParameterized
		{
			get
			{
				return false;
			}
		}

		public NullableConverter(JsonConverter<T> elementConverter)
		{
		}

		internal override bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, [ScopedRef] ref ReadStack state, out T? value)
		{
			value = null;
			return false;
		}

		internal override bool OnTryWrite(Utf8JsonWriter writer, T? value, JsonSerializerOptions options, ref WriteStack state)
		{
			return false;
		}

		public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		public override void Write(Utf8JsonWriter writer, T? value, JsonSerializerOptions options)
		{
		}

		internal override T? ReadNumberWithCustomHandling(ref Utf8JsonReader reader, JsonNumberHandling numberHandling, JsonSerializerOptions options)
		{
			return null;
		}

		internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, T? value, JsonNumberHandling handling)
		{
		}
	}
}
