using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Sentry.Infrastructure;
using Sentry.Internal;
using Sentry.Internal.Http;
using Sentry.Protocol.Envelopes;

namespace Sentry.Http
{
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class HttpTransportBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CHandleFailureAsync_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public HttpTransportBase _003C_003E4__this;

			[Nullable(0)]
			public HttpResponseMessage response;

			[Nullable(0)]
			public Envelope envelope;

			public CancellationToken cancellationToken;

			private SentryId? _003CeventId_003E5__2;

			[Nullable(0)]
			private ConfiguredTaskAwaitable<JsonElement>.ConfiguredTaskAwaiter _003C_003Eu__1;

			[Nullable(0)]
			private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__2;

			[Nullable(0)]
			private string _003Cdestination_003E5__3;

			[Nullable(0)]
			private Stream _003CenvelopeFile_003E5__4;

			[Nullable(0)]
			private Stream _003C_003E7__wrap4;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__3;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CHandleSuccessAsync_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public HttpTransportBase _003C_003E4__this;

			[Nullable(0)]
			public Envelope envelope;

			public CancellationToken cancellationToken;

			[Nullable(new byte[] { 0, 1 })]
			private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		internal const string DefaultErrorMessage = "No message";

		private readonly SentryOptions _options;

		[Nullable(2)]
		private readonly BackpressureMonitor _backpressureMonitor;

		private readonly ISystemClock _clock;

		[Nullable(new byte[] { 1, 1, 2 })]
		private readonly Func<string, string> _getEnvironmentVariable;

		[Nullable(2)]
		private string _lastDiscardedSessionInitId;

		private readonly string _typeName;

		[CompilerGenerated]
		private readonly ConcurrentDictionary<RateLimitCategory, DateTimeOffset> _003CCategoryLimitResets_003Ek__BackingField;

		internal ConcurrentDictionary<RateLimitCategory, DateTimeOffset> CategoryLimitResets
		{
			[CompilerGenerated]
			get
			{
				return _003CCategoryLimitResets_003Ek__BackingField;
			}
		}

		protected HttpTransportBase(SentryOptions options, [Nullable(new byte[] { 2, 1, 2 })] Func<string, string> getEnvironmentVariable = null, [Nullable(2)] ISystemClock clock = null)
		{
		}

		[NullableContext(2)]
		internal HttpTransportBase([Nullable(1)] SentryOptions options, BackpressureMonitor backpressureMonitor, [Nullable(new byte[] { 2, 1, 2 })] Func<string, string> getEnvironmentVariable = null, ISystemClock clock = null)
		{
		}

		protected internal Envelope ProcessEnvelope(Envelope envelope)
		{
			return null;
		}

		private void ProcessEnvelopeItem(DateTimeOffset now, EnvelopeItem item, List<EnvelopeItem> items)
		{
		}

		protected internal virtual HttpRequestMessage CreateRequest(Envelope envelope)
		{
			return null;
		}

		protected void HandleResponse(HttpResponseMessage response, Envelope envelope)
		{
		}

		protected Task HandleResponseAsync(HttpResponseMessage response, Envelope envelope, CancellationToken cancellationToken)
		{
			return null;
		}

		protected Stream ReadStreamFromHttpContent(HttpContent content)
		{
			return null;
		}

		private void ExtractRateLimits(HttpHeaders responseHeaders)
		{
		}

		private void HandleSuccess(Envelope envelope)
		{
		}

		[AsyncStateMachine(typeof(_003CHandleSuccessAsync_003Ed__20))]
		private Task HandleSuccessAsync(Envelope envelope, CancellationToken cancellationToken)
		{
			return null;
		}

		private void LogEnvelopeSent(Envelope envelope, [Nullable(2)] string payload = null)
		{
		}

		private void HandleFailure(HttpResponseMessage response, Envelope envelope)
		{
		}

		[AsyncStateMachine(typeof(_003CHandleFailureAsync_003Ed__23))]
		private Task HandleFailureAsync(HttpResponseMessage response, Envelope envelope, CancellationToken cancellationToken)
		{
			return null;
		}

		private void IncrementDiscardsForHttpFailure(HttpStatusCode responseStatusCode, Envelope envelope)
		{
		}

		private void LogFailure(string responseString, HttpStatusCode responseStatusCode, SentryId? eventId)
		{
		}

		private void LogFailure(JsonElement responseJson, HttpStatusCode responseStatusCode, SentryId? eventId)
		{
		}

		private void LogRequestTooLarge(SentryId? eventId, string responseDetail)
		{
		}

		private void LogRateLimited(SentryId? eventId, string responseDetail)
		{
		}

		private static bool HasJsonContent(HttpContent content)
		{
			return false;
		}
	}
}
