using System;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Http.Ping;
using UnityEngine;

namespace Framework.UnityHttp.Ping;

public class UnityPing : IPing
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetPing_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncBuilder<IEither<PingError, long>> _003C_003Et__builder;

		public IPAddress address;

		public UnityPing _003C_003E4__this;

		private Ping _003Cping_003E5__2;

		private double _003Cdeadline_003E5__3;

		private Awaiter _003C_003Eu__1;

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

	private static readonly IEither<PingError, long> _timeoutError;

	private static readonly IEither<PingError, long> _unknownError;

	private readonly TimeSpan _timeout;

	public UnityPing(TimeSpan timeout)
	{
	}

	[AsyncStateMachine(typeof(_003CGetPing_003Ed__4))]
	public IAwaiter<IEither<PingError, long>> GetPing(IPAddress address)
	{
		return null;
	}
}
