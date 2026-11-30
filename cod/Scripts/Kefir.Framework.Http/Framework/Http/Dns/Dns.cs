using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.SynchronizationContext;

namespace Framework.Http.Dns
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class Dns : IDns
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass5_0
		{
			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 1, 1, 1 })]
			public IDeferred<IEither<DnsError, IReadOnlyList<IPAddress>>> deferred;

			internal void _003CGetHostAddressesAsync_003Eb__0()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass5_1
		{
			[System.Runtime.CompilerServices.Nullable(0)]
			public IPAddress[] addresses;

			[System.Runtime.CompilerServices.Nullable(0)]
			public _003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals1;

			internal void _003CGetHostAddressesAsync_003Eb__1()
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetHostAddressesAsync_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 1, 1, 1 })]
			public IDeferred<IEither<DnsError, IReadOnlyList<IPAddress>>> deferred;

			[System.Runtime.CompilerServices.Nullable(0)]
			public string host;

			[System.Runtime.CompilerServices.Nullable(0)]
			public Dns _003C_003E4__this;

			[System.Runtime.CompilerServices.Nullable(0)]
			private _003C_003Ec__DisplayClass5_1 _003C_003E8__1;

			[System.Runtime.CompilerServices.Nullable(0)]
			private _003C_003Ec__DisplayClass5_0 _003C_003E8__2;

			[System.Runtime.CompilerServices.Nullable(0)]
			private ConfiguredTaskAwaitable<IPAddress[]>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		private static readonly IEither<DnsError, IReadOnlyList<IPAddress>> _timeoutError;

		private readonly IActionQueue _queue;

		private readonly TimeSpan _timeout;

		public Dns(IActionQueue queue, TimeSpan timeout)
		{
		}

		public IAwaiter<IEither<DnsError, IReadOnlyList<IPAddress>>> GetHostAddresses(string host)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CGetHostAddressesAsync_003Ed__5))]
		private void GetHostAddressesAsync(string host, IDeferred<IEither<DnsError, IReadOnlyList<IPAddress>>> deferred)
		{
		}

		private void Enqueue(Action command)
		{
		}
	}
}
