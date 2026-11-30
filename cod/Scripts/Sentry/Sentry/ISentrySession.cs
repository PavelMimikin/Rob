using System;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(2)]
	public interface ISentrySession
	{
		SentryId Id { get; }

		string DistinctId { get; }

		DateTimeOffset StartTimestamp { get; }

		[Nullable(1)]
		string Release
		{
			[NullableContext(1)]
			get;
		}

		string Environment { get; }

		string IpAddress { get; }

		string UserAgent { get; }

		int ErrorCount { get; }
	}
}
