using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Sentry.Ben.BlockingDetector
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class DetectBlockingSynchronizationContext : SynchronizationContext
	{
		private readonly IBlockingMonitor _monitor;

		[Nullable(2)]
		private readonly SynchronizationContext _syncCtx;

		internal int _isSuppressed;

		internal void Suppress()
		{
		}

		internal void Restore()
		{
		}

		public DetectBlockingSynchronizationContext(IBlockingMonitor monitor)
		{
		}

		public DetectBlockingSynchronizationContext(IBlockingMonitor monitor, [Nullable(2)] SynchronizationContext syncCtx)
		{
		}

		public override int Wait(IntPtr[] waitHandles, bool waitAll, int millisecondsTimeout)
		{
			return 0;
		}

		private int WaitInternal(IntPtr[] waitHandles, bool waitAll, int millisecondsTimeout)
		{
			return 0;
		}
	}
}
