using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Infrastructure;

namespace Sentry.Internal.Http;

internal class RetryAfterHandler : DelegatingHandler
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<HttpResponseMessage> _003C_003Et__builder;

		public RetryAfterHandler _003C_003E4__this;

		public HttpRequestMessage request;

		public CancellationToken cancellationToken;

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

	private readonly ISystemClock _clock;

	private const HttpStatusCode TooManyRequests = HttpStatusCode.TooManyRequests;

	internal static readonly TimeSpan DefaultRetryAfterDelay;

	private long _retryAfterUtcTicks;

	internal long RetryAfterUtcTicks => 0L;

	public RetryAfterHandler(HttpMessageHandler innerHandler)
	{
	}

	internal RetryAfterHandler(HttpMessageHandler innerHandler, ISystemClock clock)
	{
	}

	[AsyncStateMachine(typeof(_003CSendAsync_003Ed__8))]
	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return null;
	}

	private DateTimeOffset GetRetryAfterTimestamp(HttpResponseMessage response)
	{
		return default;
	}
}
