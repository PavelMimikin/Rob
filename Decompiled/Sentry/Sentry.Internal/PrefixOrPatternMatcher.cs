using System;

namespace Sentry.Internal;

internal class PrefixOrPatternMatcher : IStringOrRegexMatcher
{
	public PrefixOrPatternMatcher(StringComparison comparison = StringComparison.OrdinalIgnoreCase)
	{
	}

	public bool IsMatch(StringOrRegex stringOrRegex, string value)
	{
		return false;
	}
}
