using System;

namespace Sentry.Unity
{
	[Obsolete("Use ContentBasedThrottler instead. This class will be removed in a future version.")]
	internal sealed class LogTimeDebounce : TimeDebounceBase
	{
		public LogTimeDebounce(TimeSpan debounceOffset)
		{
		}
	}
}
