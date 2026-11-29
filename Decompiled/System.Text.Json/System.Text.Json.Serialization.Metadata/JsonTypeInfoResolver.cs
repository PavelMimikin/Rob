namespace System.Text.Json.Serialization.Metadata;

public static class JsonTypeInfoResolver
{
	internal static IJsonTypeInfoResolver Empty { get; }

	public static IJsonTypeInfoResolver Combine(params ReadOnlySpan<IJsonTypeInfoResolver?> resolvers)
	{
		return null;
	}

	internal static bool IsCompatibleWithOptions(this IJsonTypeInfoResolver resolver, JsonSerializerOptions options)
	{
		return false;
	}
}
