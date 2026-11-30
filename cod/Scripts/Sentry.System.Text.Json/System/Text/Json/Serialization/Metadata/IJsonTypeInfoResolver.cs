using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	[NullableContext(1)]
	internal interface IJsonTypeInfoResolver
	{
		JsonTypeInfo GetTypeInfo(Type type, JsonSerializerOptions options);
	}
}
