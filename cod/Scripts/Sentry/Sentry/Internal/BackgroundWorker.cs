using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Extensibility;
using Sentry.Protocol.Envelopes;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class BackgroundWorker : IBackgroundWorker, IDisposable
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass23_0
		{
			[Nullable(0)]
			public TaskCompletionSource<bool> completionSource;

			public int counter;

			public int depth;

			[Nullable(0)]
			public BackgroundWorker _003C_003E4__this;

			internal void _003CDoFlushAsync_003Eb__0()
			{
			}

			internal void _003CDoFlushAsync_003Eg__EventFlushedCallback_007C1([Nullable(2)] object _, EventArgs __)
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CDoFlushAsync_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public BackgroundWorker _003C_003E4__this;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			private _003C_003Ec__DisplayClass23_0 _003C_003E8__1;

			[Nullable(0)]
			private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CDoWorkAsync_003Ed__21 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public BackgroundWorker _003C_003E4__this;

			[Nullable(0)]
			private CancellationTokenSource _003CshutdownTimeout_003E5__2;

			private bool _003CshutdownRequested_003E5__3;

			[Nullable(0)]
			private Envelope _003Cenvelope_003E5__4;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			private SentryId? _003CeventId_003E5__5;

			[Nullable(0)]
			private Envelope _003C__003E5__6;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CFlushAsync_003Ed__22 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public BackgroundWorker _003C_003E4__this;

			public TimeSpan timeout;

			[Nullable(0)]
			private CancellationTokenSource _003CtimeoutSource_003E5__2;

			[Nullable(0)]
			private CancellationTokenSource _003CtimeoutWithShutdown_003E5__3;

			[Nullable(0)]
			private object _003C_003E7__wrap3;

			private int _003C_003E7__wrap4;

			[Nullable(0)]
			private Stopwatch _003Cstopwatch_003E5__6;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendFinalClientReportAsync_003Ed__24 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public BackgroundWorker _003C_003E4__this;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			private Envelope _003Cenvelope_003E5__2;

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

		private readonly ITransport _transport;

		private readonly SentryOptions _options;

		[Nullable(2)]
		private readonly BackpressureMonitor _backpressureMonitor;

		private readonly ConcurrentQueueLite<Envelope> _queue;

		private readonly int _maxItems;

		private readonly CancellationTokenSource _shutdownSource;

		private readonly SemaphoreSlim _queuedEnvelopeSemaphore;

		private bool _disposed;

		private int _currentItems;

		[CompilerGenerated]
		private readonly Task _003CWorkerTask_003Ek__BackingField;

		internal Task WorkerTask
		{
			[CompilerGenerated]
			get
			{
				return _003CWorkerTask_003Ek__BackingField;
			}
		}

		public int QueuedItems
		{
			get
			{
				return 0;
			}
		}

		[Nullable(2)]
		internal event EventHandler OnFlushObjectReceived
		{
			[NullableContext(2)]
			[CompilerGenerated]
			add
			{
			}
			[NullableContext(2)]
			[CompilerGenerated]
			remove
			{
			}
		}

		public BackgroundWorker(ITransport transport, SentryOptions options, [Nullable(2)] BackpressureMonitor backpressureMonitor, [Nullable(2)] CancellationTokenSource shutdownSource = null, [Nullable(new byte[] { 2, 1 })] ConcurrentQueueLite<Envelope> queue = null)
		{
		}

		public bool EnqueueEnvelope(Envelope envelope)
		{
			return false;
		}

		public bool EnqueueEnvelope(Envelope envelope, bool process)
		{
			return false;
		}

		public void ProcessQueuedItems(int count)
		{
		}

		[AsyncStateMachine(typeof(_003CDoWorkAsync_003Ed__21))]
		private Task DoWorkAsync()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CFlushAsync_003Ed__22))]
		public Task FlushAsync(TimeSpan timeout)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CDoFlushAsync_003Ed__23))]
		private Task DoFlushAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSendFinalClientReportAsync_003Ed__24))]
		private Task SendFinalClientReportAsync(CancellationToken cancellationToken)
		{
			return null;
		}

		public void Dispose()
		{
		}
	}
}
