using System;
using System.Runtime.CompilerServices;
using Sentry.Internal;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class SubstringOrPatternMatcher : IStringOrRegexMatcher
	{
		[CompilerGenerated]
		private static readonly SubstringOrPatternMatcher _003CDefault_003Ek__BackingField;

		internal static SubstringOrPatternMatcher Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		public SubstringOrPatternMatcher(StringComparison comparison = StringComparison.OrdinalIgnoreCase)
		{
		}

		public bool IsMatch(StringOrRegex stringOrRegex, string value)
		{
			return false;
		}
	}
}
