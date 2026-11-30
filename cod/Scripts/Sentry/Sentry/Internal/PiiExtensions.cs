using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class PiiExtensions
	{
		internal const string RedactedText = "[Filtered]";

		private static readonly Regex AuthRegex;

		private static readonly Regex UserInfoMatcher;

		public static string RedactUrl(this string data)
		{
			return null;
		}

		private static string RedactAuth(string data)
		{
			return null;
		}
	}
}
