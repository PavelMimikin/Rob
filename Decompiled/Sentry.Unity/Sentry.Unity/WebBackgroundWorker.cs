using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Sentry.Extensibility;
using Sentry.Protocol.Envelopes;

namespace Sentry.Unity;

internal class WebBackgroundWorker : IBackgroundWorker
{
	[CompilerGenerated]
	private sealed class _003CSendAndTrack_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WebBackgroundWorker _003C_003E4__this;

		public Envelope envelope;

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
		public _003CSendAndTrack_003Ed__5(int _003C_003E1__state)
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

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	private readonly SentryMonoBehaviour _behaviour;

	private readonly UnityWebRequestTransport _transport;

	private int _pendingItems;

	public int QueuedItems => 0;

	public WebBackgroundWorker(SentryUnityOptions options, SentryMonoBehaviour behaviour)
	{
	}

	public bool EnqueueEnvelope(Envelope envelope)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CSendAndTrack_003Ed__5))]
	private IEnumerator SendAndTrack(Envelope envelope)
	{
		return null;
	}

	public Task FlushAsync(TimeSpan timeout)
	{
		return null;
	}
}
