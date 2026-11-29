using System.Collections.Generic;
using Sentry.Internal;

namespace Sentry;

internal static class StringOrRegexExtensions
{
	public static bool MatchesAny(this string parameter, IEnumerable<StringOrRegex>? patterns, IStringOrRegexMatcher matcher)
	{
		return false;
	}

	public static bool MatchesSubstringOrRegex(this IEnumerable<StringOrRegex>? patterns, string parameter)
	{
		return false;
	}

	public static IList<T> WithConfigBinding<T>(this IList<T> value) where T : notnull, StringOrRegex
	{
		return null;
	}
}
