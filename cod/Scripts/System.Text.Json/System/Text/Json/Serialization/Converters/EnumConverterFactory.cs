using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Serialization.Converters
{
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	internal sealed class EnumConverterFactory : JsonConverterFactory
	{
		internal static class Helpers
		{
			public static bool IsSupportedTypeCode(TypeCode typeCode)
			{
				return false;
			}

			public static JsonConverter<T> Create<T>(EnumConverterOptions converterOptions, JsonSerializerOptions options, JsonNamingPolicy namingPolicy = null) where T : struct, Enum
			{
				return null;
			}
		}

		public override bool CanConvert(Type type)
		{
			return false;
		}

		public override JsonConverter CreateConverter(Type type, JsonSerializerOptions options)
		{
			return null;
		}

		[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2071:UnrecognizedReflectionPattern", Justification = "'EnumConverter<T> where T : struct' implies 'T : new()', so the trimmer is warning calling MakeGenericType here because enumType's constructors are not annotated. But EnumConverter doesn't call new T(), so this is safe.")]
		[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2070:UnrecognizedReflectionPattern", Justification = "'EnumConverter<T> where T : struct' implies 'T : new()', so the trimmer is warning calling MakeGenericType here because enumType's constructors are not annotated. But EnumConverter doesn't call new T(), so this is safe.")]
		public static JsonConverter Create(Type enumType, EnumConverterOptions converterOptions, JsonNamingPolicy namingPolicy, JsonSerializerOptions options)
		{
			return null;
		}
	}
}
