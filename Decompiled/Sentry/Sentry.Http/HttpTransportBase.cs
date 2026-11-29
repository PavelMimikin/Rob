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

namespace Sentry.Http;

public abstract class HttpTransportBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHandleFailureAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public HttpTransportBase _003C_003E4__this;

		public HttpResponseMessage response;

		public Envelope envelope;

		public CancellationToken cancellationToken;

		private SentryId? _003CeventId_003E5__2;

		private ConfiguredTaskAwaitable<JsonElement>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private string _003Cdestination_003E5__3;

		private Stream _003CenvelopeFile_003E5__4;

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
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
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

		public HttpTransportBase _003C_003E4__this;

		public Envelope envelope;

		public CancellationToken cancellationToken;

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
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	internal const string DefaultErrorMessage = "No message";

	private readonly SentryOptions _options;

	private readonly BackpressureMonitor? _backpressureMonitor;

	private readonly ISystemClock _clock;

	private readonly Func<string, string?> _getEnvironmentVariable;

	private string? _lastDiscardedSessionInitId;

	private readonly string _typeName;

	internal ConcurrentDictionary<RateLimitCategory, DateTimeOffset> CategoryLimitResets { get; }

	protected HttpTransportBase(SentryOptions options, Func<string, string?>? getEnvironmentVariable = null, ISystemClock? clock = null)
	{
	}

	internal HttpTransportBase(SentryOptions options, BackpressureMonitor? backpressureMonitor, Func<string, string?>? getEnvironmentVariable = null, ISystemClock? clock = null)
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

	private void LogEnvelopeSent(Envelope envelope, string? payload = null)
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
