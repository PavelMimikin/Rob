using System;
using System.Text.Json;

namespace Sentry.Internal;

internal static class Json
{
	public static T Parse<T>(byte[] json, Func<JsonElement, T> factory) where T : notnull
	{
		return default;
	}

	public static T Parse<T>(string json, Func<JsonElement, T> factory) where T : notnull
	{
		return default;
	}

	public static T Load<T>(IFileSystem fileSystem, string filePath, Func<JsonElement, T> factory) where T : notnull
	{
		return default;
	}
}
