using System.Runtime.CompilerServices;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class JsonMetadataServicesConverter<T> : JsonResumableConverter<T>
	{
		[CompilerGenerated]
		private readonly JsonConverter<T> _003CConverter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHandleNull_003Ek__BackingField;

		internal JsonConverter<T> Converter
		{
			[CompilerGenerated]
			get
			{
				return _003CConverter_003Ek__BackingField;
			}
		}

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

		internal override bool ConstructorIsParameterized
		{
			get
			{
				return false;
			}
		}

		internal override bool SupportsCreateObjectDelegate
		{
			get
			{
				return false;
			}
		}

		internal override bool CanHaveMetadata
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

		public JsonMetadataServicesConverter(JsonConverter<T> converter)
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

		internal override void ConfigureJsonTypeInfo(JsonTypeInfo jsonTypeInfo, JsonSerializerOptions options)
		{
		}
	}
}
