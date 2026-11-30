using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Extensibility;
using Sentry.Infrastructure;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class BackpressureMonitor : IDisposable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CDoWorkAsync_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public BackpressureMonitor _003C_003E4__this;

			public CancellationToken cancellationToken;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		internal const int MaxDownsamples = 10;

		private const int CheckIntervalInSeconds = 10;

		private const int RecentThresholdInSeconds = 2;

		[Nullable(2)]
		private readonly IDiagnosticLogger _logger;

		private readonly ISystemClock _clock;

		private long _lastQueueOverflow;

		private long _lastRateLimitEvent;

		private int _downsampleLevel;

		private static readonly long RecencyThresholdTicks;

		private static readonly long CheckIntervalTicks;

		private readonly CancellationTokenSource _cts;

		private readonly Task _workerTask;

		internal int DownsampleLevel
		{
			get
			{
				return 0;
			}
		}

		internal long LastQueueOverflowTicks
		{
			get
			{
				return 0L;
			}
		}

		internal long LastRateLimitEventTicks
		{
			get
			{
				return 0L;
			}
		}

		public double DownsampleFactor
		{
			get
			{
				return 0.0;
			}
		}

		internal bool IsHealthy
		{
			get
			{
				return false;
			}
		}

		[NullableContext(2)]
		public BackpressureMonitor(IDiagnosticLogger logger, ISystemClock clock = null, bool enablePeriodicHealthCheck = true)
		{
		}

		internal void SetDownsampleLevel(int level)
		{
		}

		internal void IncrementDownsampleLevel()
		{
		}

		public void RecordRateLimitHit(DateTimeOffset when)
		{
		}

		public void RecordQueueOverflow()
		{
		}

		[AsyncStateMachine(typeof(_003CDoWorkAsync_003Ed__25))]
		private Task DoWorkAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		internal void DoHealthCheck()
		{
		}

		public void Dispose()
		{
		}
	}
}
