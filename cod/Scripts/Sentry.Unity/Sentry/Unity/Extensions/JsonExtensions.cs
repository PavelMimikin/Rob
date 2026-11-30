using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Sentry.Unity.Extensions
{
	internal static class JsonExtensions
	{
		[NullableContext(1)]
		public static JsonElement? GetPropertyOrNull(this JsonElement json, string name)
		{
			return null;
		}

		public static TEnum? GetEnumOrNull<TEnum>(this JsonElement json, [Nullable(1)] string name) where TEnum : struct
		{
			return null;
		}
	}
}
