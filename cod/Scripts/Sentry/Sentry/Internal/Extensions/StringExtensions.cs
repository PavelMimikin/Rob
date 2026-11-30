using System.Runtime.CompilerServices;

namespace Sentry.Internal.Extensions
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class StringExtensions
	{
		public static string ToSnakeCase(this string str)
		{
			return null;
		}

		[NullableContext(2)]
		public static string NullIfWhitespace(this string str)
		{
			return null;
		}

		public static long ParseHexAsLong(this string str)
		{
			return 0L;
		}
	}
}
