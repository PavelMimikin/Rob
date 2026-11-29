using System;

namespace Sentry.Unity;

[Obsolete("Use ContentBasedThrottler instead. This class will be removed in a future version.")]
internal class TimeDebounceBase : IUnityLogMessageDebounce
{
	protected TimeSpan DebounceOffset;

	private DateTimeOffset? _barrierOffset;

	private static DateTimeOffset Now => default;

	public bool Debounced()
	{
		return false;
	}
}
