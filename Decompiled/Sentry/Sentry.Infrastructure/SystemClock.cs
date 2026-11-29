using System;

namespace Sentry.Infrastructure;

public sealed class SystemClock : ISystemClock
{
	public static readonly SystemClock Clock;

	private SystemClock()
	{
	}

	public DateTimeOffset GetUtcNow()
	{
		return default;
	}
}
