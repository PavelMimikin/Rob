using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Serialization.Converters
{
	[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
	internal sealed class FSharpTypeConverterFactory : JsonConverterFactory
	{
		private ObjectConverterFactory _recordConverterFactory;

		[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
		public FSharpTypeConverterFactory()
		{
		}

		[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2026:RequiresUnreferencedCode", Justification = "The ctor is marked RequiresUnreferencedCode.")]
		public override bool CanConvert(Type typeToConvert)
		{
			return false;
		}

		[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2026:RequiresUnreferencedCode", Justification = "The ctor is marked RequiresUnreferencedCode.")]
		[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2055:MakeGenericType", Justification = "The ctor is marked RequiresUnreferencedCode.")]
		public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}
	}
}
