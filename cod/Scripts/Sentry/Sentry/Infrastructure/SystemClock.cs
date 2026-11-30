using System;
using System.Runtime.CompilerServices;

namespace Sentry.Infrastructure
{
	public sealed class SystemClock : ISystemClock
	{
		[Nullable(1)]
		public static readonly SystemClock Clock;

		private SystemClock()
		{
		}

		public DateTimeOffset GetUtcNow()
		{
			return default(DateTimeOffset);
		}
	}
}
