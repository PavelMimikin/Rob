using System;

namespace Sentry.Unity
{
	[Obsolete("Use ContentBasedThrottler instead. This class will be removed in a future version.")]
	internal sealed class WarningTimeDebounce : TimeDebounceBase
	{
		public WarningTimeDebounce(TimeSpan debounceOffset)
		{
		}
	}
}
