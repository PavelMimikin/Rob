using System.Text.RegularExpressions;

namespace Sentry.Internal;

internal static class OriginHelper
{
	internal const string Manual = "manual";

	private const string ValidOriginPattern = "^(auto|manual)(\\.[\\w]+){0,3}$";

	private static readonly Regex ValidOrigin;

	public static bool IsValidOrigin(string? value)
	{
		return false;
	}

	internal static string TryParse(string origin)
	{
		return null;
	}

	public static void SetOrigin(this ISpan span, string origin)
	{
	}
}
