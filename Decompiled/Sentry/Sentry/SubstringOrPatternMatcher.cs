using System;
using Sentry.Internal;

namespace Sentry;

internal class SubstringOrPatternMatcher : IStringOrRegexMatcher
{
	internal static SubstringOrPatternMatcher Default { get; }

	public SubstringOrPatternMatcher(StringComparison comparison = StringComparison.OrdinalIgnoreCase)
	{
	}

	public bool IsMatch(StringOrRegex stringOrRegex, string value)
	{
		return false;
	}
}
