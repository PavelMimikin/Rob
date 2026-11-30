using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Core.Unit;

namespace Core
{
	public static class SchedulerExtensions
	{
		[CompilerGenerated]
		private sealed class _003CDelayRoutine_003Ed__1 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TimeSpan delay;

			public IDeferred<Unit> deferred;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CDelayRoutine_003Ed__1(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CWaitWhileRoutine_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TimeSpan timeout;

			public Func<bool> condition;

			public IDeferred<Unit> deferred;

			private float _003CtimeoutTs_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CWaitWhileRoutine_003Ed__3(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public static IAwaiter<Unit> Delay(this IScheduler scheduler, TimeSpan delay)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDelayRoutine_003Ed__1))]
		private static IEnumerator DelayRoutine(TimeSpan delay, IDeferred<Unit> deferred)
		{
			return null;
		}

		public static IAwaiter<Unit> WaitWhile(this IScheduler scheduler, Func<bool> condition, TimeSpan timeout)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CWaitWhileRoutine_003Ed__3))]
		private static IEnumerator WaitWhileRoutine(Func<bool> condition, TimeSpan timeout, IDeferred<Unit> deferred)
		{
			return null;
		}
	}
}
