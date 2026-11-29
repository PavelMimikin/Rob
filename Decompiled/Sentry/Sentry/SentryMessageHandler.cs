using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Sentry;

public abstract class SentryMessageHandler : DelegatingHandler
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<HttpResponseMessage> _003C_003Et__builder;

		public HttpRequestMessage request;

		public SentryMessageHandler _003C_003E4__this;

		public CancellationToken cancellationToken;

		private string _003Cmethod_003E5__2;

		private string _003Curl_003E5__3;

		private ISpan _003Cspan_003E5__4;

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
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly IHub _hub;

	private readonly SentryOptions? _options;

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

	internal SentryMessageHandler(IHub? hub, SentryOptions? options, HttpMessageHandler? innerHandler = null)
	{
	}

	protected internal abstract ISpan ProcessRequest(HttpRequestMessage request, string method, string url);

	protected internal abstract void HandleResponse(HttpResponseMessage response, ISpan? span, string method, string url);

	[AsyncStateMachine(typeof(_003CSendAsync_003Ed__10))]
	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return null;
	}

	private void PropagateTraceHeaders(HttpRequestMessage request, string url, ISpan? parentSpan)
	{
	}

	private void AddSentryTraceHeader(HttpRequestMessage request, ISpan? parentSpan)
	{
	}

	private void AddBaggageHeader(HttpRequestMessage request)
	{
	}

	private void AddTraceparentHeader(HttpRequestMessage request, ISpan? parentSpan)
	{
	}
}
