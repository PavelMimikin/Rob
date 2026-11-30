using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using Sentry.Http;
using Sentry.Protocol.Envelopes;
using UnityEngine.Networking;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class UnityWebRequestTransport : HttpTransportBase
	{
		[CompilerGenerated]
		private sealed class _003CSendEnvelopeAsync_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			[Nullable(0)]
			private object _003C_003E2__current;

			[Nullable(0)]
			public UnityWebRequestTransport _003C_003E4__this;

			[Nullable(0)]
			public Envelope envelope;

			[Nullable(0)]
			private Envelope _003CprocessedEnvelope_003E5__2;

			[Nullable(0)]
			private UnityWebRequest _003Cwww_003E5__3;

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
			public _003CSendEnvelopeAsync_003Ed__2(int _003C_003E1__state)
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

		private readonly SentryUnityOptions _options;

		public UnityWebRequestTransport(SentryUnityOptions options)
			: base(null)
		{
		}

		[IteratorStateMachine(typeof(_003CSendEnvelopeAsync_003Ed__2))]
		internal IEnumerator SendEnvelopeAsync(Envelope envelope)
		{
			return null;
		}

		private UnityWebRequest CreateWebRequest(HttpRequestMessage message)
		{
			return null;
		}

		private HttpResponseMessage GetResponse(UnityWebRequest www)
		{
			return null;
		}
	}
}
