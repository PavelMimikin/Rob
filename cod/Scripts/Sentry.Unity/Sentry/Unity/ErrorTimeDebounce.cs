using System;

namespace Sentry.Unity
{
	[Obsolete("Use ContentBasedThrottler instead. This class will be removed in a future version.")]
	internal sealed class ErrorTimeDebounce : TimeDebounceBase
	{
		public ErrorTimeDebounce(TimeSpan debounceOffset)
		{
		}
	}
}
