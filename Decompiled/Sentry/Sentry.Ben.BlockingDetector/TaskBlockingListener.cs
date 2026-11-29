using System;
using System.Collections.ObjectModel;
using System.Diagnostics.Tracing;

namespace Sentry.Ben.BlockingDetector;

internal class TaskBlockingListener : EventListener
{
	internal static readonly Guid s_tplGuid;

	private readonly IBlockingMonitor _monitor;

	private readonly ITaskBlockingListenerState _state;

	private static Lazy<StaticTaskBlockingListenerState> LazyDefaultState => null;

	internal static StaticTaskBlockingListenerState DefaultState => null;

	public TaskBlockingListener(IBlockingMonitor monitor)
	{
	}

	internal TaskBlockingListener(IBlockingMonitor monitor, ITaskBlockingListenerState? state)
	{
	}

	protected override void OnEventSourceCreated(EventSource eventSource)
	{
	}

	protected override void OnEventWritten(EventWrittenEventArgs eventData)
	{
	}

	internal void DoHandleEvent(int eventId, ReadOnlyCollection<object?>? payload)
	{
	}
}
