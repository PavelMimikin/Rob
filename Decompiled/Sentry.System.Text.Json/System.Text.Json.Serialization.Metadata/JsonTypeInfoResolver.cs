namespace System.Text.Json.Serialization.Metadata;

internal static class JsonTypeInfoResolver
{
	internal static IJsonTypeInfoResolver Empty { get; }

	public static IJsonTypeInfoResolver Combine(params IJsonTypeInfoResolver?[] resolvers)
	{
		return null;
	}

	public static IJsonTypeInfoResolver WithAddedModifier(this IJsonTypeInfoResolver resolver, Action<JsonTypeInfo> modifier)
	{
		return null;
	}

	internal static bool IsCompatibleWithOptions(this IJsonTypeInfoResolver resolver, JsonSerializerOptions options)
	{
		return false;
	}
}
