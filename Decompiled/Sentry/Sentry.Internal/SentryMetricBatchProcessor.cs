using System;
using Sentry.Extensibility;

namespace Sentry.Internal;

internal sealed class SentryMetricBatchProcessor : BatchProcessor<SentryMetric>
{
	internal SentryMetricBatchProcessor(IHub hub, int batchCount, TimeSpan batchInterval, IClientReportRecorder clientReportRecorder, IDiagnosticLogger? diagnosticLogger)
		: base((IHub)null, 0, default(TimeSpan), (IClientReportRecorder)null, (IDiagnosticLogger?)null)
	{
	}

	protected override void CaptureEnvelope(IHub hub, SentryMetric[] items)
	{
	}
}
