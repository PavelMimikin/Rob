using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IJsonTypeInfoResolver
	{
		JsonTypeInfo GetTypeInfo(Type type, JsonSerializerOptions options);
	}
}
