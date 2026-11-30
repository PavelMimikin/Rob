using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Serialization.Converters
{
	[RequiresDynamicCode("JSON serialization and deserialization might require types that cannot be statically analyzed and might need runtime code generation. Use System.Text.Json source generation for native AOT applications.")]
	internal sealed class IEnumerableConverterFactory : JsonConverterFactory
	{
		private static readonly IDictionaryConverter<IDictionary> s_converterForIDictionary;

		private static readonly IEnumerableConverter<IEnumerable> s_converterForIEnumerable;

		private static readonly IListConverter<IList> s_converterForIList;

		[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
		public IEnumerableConverterFactory()
		{
		}

		public override bool CanConvert(Type typeToConvert)
		{
			return false;
		}

		[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2026:RequiresUnreferencedCode", Justification = "The ctor is marked RequiresUnreferencedCode.")]
		public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}
	}
}
