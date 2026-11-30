using System;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Extensibility;
using Sentry.Http;
using Sentry.Infrastructure;
using Sentry.Protocol.Envelopes;

namespace Sentry.Internal.Http
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class HttpTransport : HttpTransportBase, ITransport
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendEnvelopeAsync_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public HttpTransport _003C_003E4__this;

			[Nullable(0)]
			public Envelope envelope;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			private Envelope _003CprocessedEnvelope_003E5__2;

			[Nullable(0)]
			private HttpRequestMessage _003Crequest_003E5__3;

			[Nullable(0)]
			private HttpResponseMessage _003Cresponse_003E5__4;

			[Nullable(0)]
			private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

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

		private readonly HttpClient _httpClient;

		public HttpTransport(SentryOptions options, HttpClient httpClient)
			: base(null)
		{
		}

		internal HttpTransport(SentryOptions options, HttpClient httpClient, [Nullable(2)] BackpressureMonitor backpressureMonitor, [Nullable(new byte[] { 2, 1, 2 })] Func<string, string> getEnvironmentVariable = null, [Nullable(2)] ISystemClock clock = null)
			: base(null)
		{
		}

		[AsyncStateMachine(typeof(_003CSendEnvelopeAsync_003Ed__3))]
		public virtual Task SendEnvelopeAsync(Envelope envelope, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}
	}
}
