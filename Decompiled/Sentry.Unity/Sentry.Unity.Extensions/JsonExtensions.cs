using System.Text.Json;

namespace Sentry.Unity.Extensions;

internal static class JsonExtensions
{
	public static JsonElement? GetPropertyOrNull(this JsonElement json, string name)
	{
		return null;
	}

	public static TEnum? GetEnumOrNull<TEnum>(this JsonElement json, string name) where TEnum : struct
	{
		return null;
	}
}
