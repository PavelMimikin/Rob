using System;

namespace Sentry.Unity
{
	[Obsolete("Use IErrorEventThrottler and ContentBasedThrottler instead. This interface will be removed in a future version.")]
	public interface IUnityLogMessageDebounce
	{
		bool Debounced();
	}
}
