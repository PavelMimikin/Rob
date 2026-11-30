using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Http.Dns;

namespace Framework.UnityHttp.Dns
{
	public class UnityDns : IDns
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetHostAddresses_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 0, 1, 1, 1 })]
			public AsyncBuilder<IEither<DnsError, IReadOnlyList<IPAddress>>> _003C_003Et__builder;

			public string host;

			public UnityDns _003C_003E4__this;

			private TaskAwaiter<IPAddress[]> _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[System.Runtime.CompilerServices.Nullable(1)]
		private static readonly IEither<DnsError, IReadOnlyList<IPAddress>> _timeoutError;

		private readonly TimeSpan _timeout;

		public UnityDns(TimeSpan timeout)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[AsyncStateMachine(typeof(_003CGetHostAddresses_003Ed__3))]
		public IAwaiter<IEither<DnsError, IReadOnlyList<IPAddress>>> GetHostAddresses(string host)
		{
			return null;
		}
	}
}
