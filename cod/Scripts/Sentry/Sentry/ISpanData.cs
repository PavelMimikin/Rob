using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Protocol;

namespace Sentry
{
	public interface ISpanData : ITraceContext, IHasData, IHasTags, IHasExtra
	{
		DateTimeOffset StartTimestamp { get; }

		DateTimeOffset? EndTimestamp { get; }

		bool IsFinished { get; }

		[Nullable(1)]
		IReadOnlyDictionary<string, Measurement> Measurements
		{
			[NullableContext(1)]
			get;
		}

		[NullableContext(1)]
		SentryTraceHeader GetTraceHeader();

		[NullableContext(1)]
		void SetMeasurement(string name, Measurement measurement);
	}
}
