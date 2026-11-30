using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class SentryMessageHandler : DelegatingHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendAsync_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(0)]
			public AsyncTaskMethodBuilder<HttpResponseMessage> _003C_003Et__builder;

			[Nullable(0)]
			public HttpRequestMessage request;

			[Nullable(0)]
			public SentryMessageHandler _003C_003E4__this;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			private string _003Cmethod_003E5__2;

			[Nullable(0)]
			private string _003Curl_003E5__3;

			[Nullable(0)]
			private ISpan _003Cspan_003E5__4;

			[Nullable(0)]
			private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		private readonly IHub _hub;

		[Nullable(2)]
		private readonly SentryOptions _options;

		private readonly object _innerHandlerLock;

		protected SentryMessageHandler()
		{
		}

		protected SentryMessageHandler(HttpMessageHandler innerHandler)
		{
		}

		protected SentryMessageHandler(IHub hub)
		{
		}

		protected SentryMessageHandler(HttpMessageHandler innerHandler, IHub hub)
		{
		}

		[NullableContext(2)]
		internal SentryMessageHandler(IHub hub, SentryOptions options, HttpMessageHandler innerHandler = null)
		{
		}

		protected internal abstract ISpan ProcessRequest(HttpRequestMessage request, string method, string url);

		protected internal abstract void HandleResponse(HttpResponseMessage response, [Nullable(2)] ISpan span, string method, string url);

		[AsyncStateMachine(typeof(_003CSendAsync_003Ed__10))]
		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			return null;
		}

		private void PropagateTraceHeaders(HttpRequestMessage request, string url, [Nullable(2)] ISpan parentSpan)
		{
		}

		private void AddSentryTraceHeader(HttpRequestMessage request, [Nullable(2)] ISpan parentSpan)
		{
		}

		private void AddBaggageHeader(HttpRequestMessage request)
		{
		}

		private void AddTraceparentHeader(HttpRequestMessage request, [Nullable(2)] ISpan parentSpan)
		{
		}
	}
}
