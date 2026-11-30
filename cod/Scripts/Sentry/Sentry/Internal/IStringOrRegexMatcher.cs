using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	internal interface IStringOrRegexMatcher
	{
		bool IsMatch(StringOrRegex stringOrRegex, string value);
	}
}
