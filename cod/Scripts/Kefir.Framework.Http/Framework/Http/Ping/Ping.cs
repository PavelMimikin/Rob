using System;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.SynchronizationContext;

namespace Framework.Http.Ping
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class Ping : IPing
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass4_0
		{
			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 1 })]
			public IDeferred<IEither<PingError, long>> deferred;
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass4_1
		{
			[System.Runtime.CompilerServices.Nullable(0)]
			public PingReply pingReply;

			public IPStatus status;

			[System.Runtime.CompilerServices.Nullable(0)]
			public _003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals1;

			internal void _003CGetPingAsync_003Eb__0()
			{
			}

			internal void _003CGetPingAsync_003Eb__1()
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetPingAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 1 })]
			public IDeferred<IEither<PingError, long>> deferred;

			[System.Runtime.CompilerServices.Nullable(0)]
			public IPAddress address;

			[System.Runtime.CompilerServices.Nullable(0)]
			public Ping _003C_003E4__this;

			[System.Runtime.CompilerServices.Nullable(0)]
			private _003C_003Ec__DisplayClass4_1 _003C_003E8__1;

			[System.Runtime.CompilerServices.Nullable(0)]
			private _003C_003Ec__DisplayClass4_0 _003C_003E8__2;

			[System.Runtime.CompilerServices.Nullable(0)]
			private System.Net.NetworkInformation.Ping _003Cping_003E5__2;

			[System.Runtime.CompilerServices.Nullable(0)]
			private ConfiguredTaskAwaitable<PingReply>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine([System.Runtime.CompilerServices.Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([System.Runtime.CompilerServices.Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly IActionQueue _queue;

		private readonly TimeSpan _timeout;

		public Ping(IActionQueue queue, TimeSpan timeout)
		{
		}

		public IAwaiter<IEither<PingError, long>> GetPing(IPAddress address)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CGetPingAsync_003Ed__4))]
		private void GetPingAsync(IPAddress address, IDeferred<IEither<PingError, long>> deferred)
		{
		}

		private void Enqueue(Action command)
		{
		}
	}
}
