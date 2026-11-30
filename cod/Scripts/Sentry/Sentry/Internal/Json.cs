using System;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class Json
	{
		public static T Parse<T>(byte[] json, Func<JsonElement, T> factory)
		{
			return default(T);
		}

		public static T Parse<T>(string json, Func<JsonElement, T> factory)
		{
			return default(T);
		}

		public static T Load<T>(IFileSystem fileSystem, string filePath, Func<JsonElement, T> factory)
		{
			return default(T);
		}
	}
}
