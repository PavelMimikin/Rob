using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Framework.Core.Async;

public static class Async
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAttemptWhile_003Ed__0<TLeft, TRight> : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncBuilder<IEither<IEnumerable<TLeft>, TRight>> _003C_003Et__builder;

		public Func<IAwaiter<IEither<TLeft, TRight>>> awaiter;

		public Func<bool> condition;

		private List<TLeft> _003Clist_003E5__2;

		private object _003C_003Eu__1;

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

	[AsyncStateMachine(typeof(_003CAttemptWhile_003Ed__0<, >))]
	public static IAwaiter<IEither<IEnumerable<TLeft>, TRight>> AttemptWhile<TLeft, TRight>(Func<IAwaiter<IEither<TLeft, TRight>>> awaiter, Func<bool> condition) where TLeft : notnull where TRight : notnull
	{
		return null;
	}
}
