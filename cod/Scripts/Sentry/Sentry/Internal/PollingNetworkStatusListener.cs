using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Extensibility;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class PollingNetworkStatusListener : INetworkStatusListener
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CWaitForNetworkOnlineAsync_003Ed__15 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public PollingNetworkStatusListener _003C_003E4__this;

			public CancellationToken cancellationToken;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			[Nullable(0)]
			private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__2;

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

		[Nullable(2)]
		private readonly SentryOptions _options;

		[Nullable(2)]
		private readonly IPing _testPing;

		internal int _delayInMilliseconds;

		private readonly int _maxDelayInMilliseconds;

		private readonly Func<int, int> _backoffFunction;

		private bool _online;

		private Lazy<IPing> LazyPing
		{
			get
			{
				return null;
			}
		}

		private IPing Ping
		{
			get
			{
				return null;
			}
		}

		public bool Online
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public PollingNetworkStatusListener(SentryOptions options, int initialDelayInMilliseconds = 500, int maxDelayInMilliseconds = 32000, [Nullable(2)] Func<int, int> backoffFunction = null)
		{
		}

		internal PollingNetworkStatusListener(IPing testPing, int initialDelayInMilliseconds = 500, int maxDelayInMilliseconds = 32000, [Nullable(2)] Func<int, int> backoffFunction = null)
		{
		}

		[AsyncStateMachine(typeof(_003CWaitForNetworkOnlineAsync_003Ed__15))]
		public Task WaitForNetworkOnlineAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}
	}
}
