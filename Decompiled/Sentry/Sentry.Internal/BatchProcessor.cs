using System;
using Sentry.Extensibility;

namespace Sentry.Internal;

internal abstract class BatchProcessor<TItem> : IDisposable where TItem : notnull
{
	private readonly IHub _hub;

	private readonly IClientReportRecorder _clientReportRecorder;

	private readonly IDiagnosticLogger? _diagnosticLogger;

	private readonly BatchBuffer<TItem> _buffer1;

	private readonly BatchBuffer<TItem> _buffer2;

	private BatchBuffer<TItem> _activeBuffer;

	protected BatchProcessor(IHub hub, int batchCount, TimeSpan batchInterval, IClientReportRecorder clientReportRecorder, IDiagnosticLogger? diagnosticLogger)
	{
	}

	internal void Enqueue(TItem item)
	{
	}

	internal void Flush()
	{
	}

	internal void OnIntervalElapsed()
	{
	}

	private bool TryEnqueue(BatchBuffer<TItem> buffer, TItem item)
	{
		return false;
	}

	private void SwapActiveBuffer(BatchBuffer<TItem> currentActiveBuffer)
	{
	}

	private void CaptureItems(BatchBuffer<TItem> buffer)
	{
	}

	protected abstract void CaptureEnvelope(IHub hub, TItem[] items);

	private void OnTimeoutExceeded(BatchBuffer<TItem> buffer)
	{
	}

	public void Dispose()
	{
	}
}
