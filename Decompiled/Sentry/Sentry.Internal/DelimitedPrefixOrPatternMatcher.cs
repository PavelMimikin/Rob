using System;

namespace Sentry.Internal;

internal class DelimitedPrefixOrPatternMatcher : IStringOrRegexMatcher
{
	public DelimitedPrefixOrPatternMatcher(char delimiter = '.', StringComparison comparison = StringComparison.OrdinalIgnoreCase)
	{
	}

	public bool IsMatch(StringOrRegex stringOrRegex, string value)
	{
		return false;
	}
}
