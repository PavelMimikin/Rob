using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Serialization.Converters
{
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	internal sealed class UnsupportedTypeConverterFactory : JsonConverterFactory
	{
		public override bool CanConvert(Type type)
		{
			return false;
		}

		public override JsonConverter CreateConverter(Type type, JsonSerializerOptions options)
		{
			return null;
		}

		internal static JsonConverter CreateUnsupportedConverterForType(Type type, string errorMessage = null)
		{
			return null;
		}
	}
}
