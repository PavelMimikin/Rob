using System;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	internal class DelimitedPrefixOrPatternMatcher : IStringOrRegexMatcher
	{
		public DelimitedPrefixOrPatternMatcher(char delimiter = '.', StringComparison comparison = StringComparison.OrdinalIgnoreCase)
		{
		}

		[NullableContext(1)]
		public bool IsMatch(StringOrRegex stringOrRegex, string value)
		{
			return false;
		}
	}
}
