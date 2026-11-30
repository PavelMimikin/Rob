using System;
using System.Collections.ObjectModel;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;

namespace Sentry.Ben.BlockingDetector
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class TaskBlockingListener : EventListener
	{
		internal static readonly Guid s_tplGuid;

		private readonly IBlockingMonitor _monitor;

		private readonly ITaskBlockingListenerState _state;

		private static Lazy<StaticTaskBlockingListenerState> LazyDefaultState
		{
			get
			{
				return null;
			}
		}

		internal static StaticTaskBlockingListenerState DefaultState
		{
			get
			{
				return null;
			}
		}

		public TaskBlockingListener(IBlockingMonitor monitor)
		{
		}

		internal TaskBlockingListener(IBlockingMonitor monitor, [Nullable(2)] ITaskBlockingListenerState state)
		{
		}

		protected override void OnEventSourceCreated(EventSource eventSource)
		{
		}

		protected override void OnEventWritten(EventWrittenEventArgs eventData)
		{
		}

		[NullableContext(2)]
		internal void DoHandleEvent(int eventId, ReadOnlyCollection<object> payload)
		{
		}
	}
}
