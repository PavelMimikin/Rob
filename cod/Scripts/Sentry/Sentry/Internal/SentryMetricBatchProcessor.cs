using System;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(new byte[] { 0, 1 })]
	internal sealed class SentryMetricBatchProcessor : BatchProcessor<SentryMetric>
	{
		internal SentryMetricBatchProcessor(IHub hub, int batchCount, TimeSpan batchInterval, IClientReportRecorder clientReportRecorder, [Nullable(2)] IDiagnosticLogger diagnosticLogger)
			: base((IHub)null, 0, default(TimeSpan), (IClientReportRecorder)null, (IDiagnosticLogger)null)
		{
		}

		protected override void CaptureEnvelope(IHub hub, SentryMetric[] items)
		{
		}
	}
}
