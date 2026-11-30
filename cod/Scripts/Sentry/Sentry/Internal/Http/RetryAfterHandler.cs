using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Infrastructure;

namespace Sentry.Internal.Http
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class RetryAfterHandler : DelegatingHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendAsync_003Ed__8 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[Nullable(0)]
			public AsyncTaskMethodBuilder<HttpResponseMessage> _003C_003Et__builder;

			[Nullable(0)]
			public RetryAfterHandler _003C_003E4__this;

			[Nullable(0)]
			public HttpRequestMessage request;

			public CancellationToken cancellationToken;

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

		private readonly ISystemClock _clock;

		private const HttpStatusCode TooManyRequests = (HttpStatusCode)429;

		internal static readonly TimeSpan DefaultRetryAfterDelay;

		private long _retryAfterUtcTicks;

		internal long RetryAfterUtcTicks
		{
			get
			{
				return 0L;
			}
		}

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
			return default(DateTimeOffset);
		}
	}
}
