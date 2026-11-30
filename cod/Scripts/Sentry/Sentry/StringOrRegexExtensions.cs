using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Internal;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class StringOrRegexExtensions
	{
		public static bool MatchesAny(this string parameter, [Nullable(new byte[] { 2, 1 })] IEnumerable<StringOrRegex> patterns, IStringOrRegexMatcher matcher)
		{
			return false;
		}

		public static bool MatchesSubstringOrRegex([Nullable(new byte[] { 2, 1 })] this IEnumerable<StringOrRegex> patterns, string parameter)
		{
			return false;
		}

		public static IList<T> WithConfigBinding<T>(this IList<T> value) where T : StringOrRegex
		{
			return null;
		}
	}
}
