using System.Text.RegularExpressions;

namespace Sentry.Internal;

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
