using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;
using UnityEngine;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class AnrWatchDogSingleThreaded : AnrWatchDog
	{
		[CompilerGenerated]
		private sealed class _003CUpdateUiStatus_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			[Nullable(0)]
			private object _003C_003E2__current;

			[Nullable(0)]
			public AnrWatchDogSingleThreaded _003C_003E4__this;

			[Nullable(0)]
			private WaitForSecondsRealtime _003CwaitForSeconds_003E5__2;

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
			public _003CUpdateUiStatus_003Ed__5(int _003C_003E1__state)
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

		private readonly Stopwatch _watch;

		private bool _stop;

		[Nullable(2)]
		private Coroutine _updateUiStatusCoroutine;

		internal AnrWatchDogSingleThreaded([Nullable(2)] IDiagnosticLogger logger, SentryMonoBehaviour monoBehaviour, TimeSpan detectionTimeout)
			: base(null, null, default(TimeSpan))
		{
		}

		internal override void Stop(bool wait = false)
		{
		}

		[IteratorStateMachine(typeof(_003CUpdateUiStatus_003Ed__5))]
		private IEnumerator UpdateUiStatus()
		{
			return null;
		}
	}
}
