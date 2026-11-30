using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Serialization
{
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	internal sealed class IAsyncEnumerableConverterFactory : JsonConverterFactory
	{
		public override bool CanConvert(Type typeToConvert)
		{
			return false;
		}

		public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		private static Type GetAsyncEnumerableInterface(Type type)
		{
			return null;
		}
	}
}
