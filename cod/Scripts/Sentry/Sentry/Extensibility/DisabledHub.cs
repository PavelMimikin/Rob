using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Sentry.Protocol.Envelopes;

namespace Sentry.Extensibility
{
	[NullableContext(1)]
	[Nullable(0)]
	public class DisabledHub : IHub, ISentryClient, ISentryScopeManager, IDisposable
	{
		public static readonly DisabledHub Instance;

		public bool IsEnabled
		{
			get
			{
				return false;
			}
		}

		public bool IsSessionActive
		{
			get
			{
				return false;
			}
		}

		public SentryId LastEventId
		{
			get
			{
				return default(SentryId);
			}
		}

		public SentryStructuredLogger Logger
		{
			get
			{
				return null;
			}
		}

		public SentryMetricEmitter Metrics
		{
			get
			{
				return null;
			}
		}

		private DisabledHub()
		{
		}

		public void ConfigureScope(Action<Scope> configureScope)
		{
		}

		public void ConfigureScope<TArg>(Action<Scope, TArg> configureScope, TArg arg)
		{
		}

		public Task ConfigureScopeAsync(Func<Scope, Task> configureScope)
		{
			return null;
		}

		public Task ConfigureScopeAsync<TArg>(Func<Scope, TArg, Task> configureScope, TArg arg)
		{
			return null;
		}

		public void SetTag(string key, string value)
		{
		}

		public void UnsetTag(string key)
		{
		}

		public IDisposable PushScope()
		{
			return null;
		}

		public IDisposable PushScope<TState>(TState state)
		{
			return null;
		}

		public ITransactionTracer StartTransaction(ITransactionContext context, [Nullable(new byte[] { 1, 1, 2 })] IReadOnlyDictionary<string, object> customSamplingContext)
		{
			return null;
		}

		public void BindException(Exception exception, ISpan span)
		{
		}

		[NullableContext(2)]
		public ISpan GetSpan()
		{
			return null;
		}

		[NullableContext(2)]
		public SentryTraceHeader GetTraceHeader()
		{
			return null;
		}

		[NullableContext(2)]
		public BaggageHeader GetBaggage()
		{
			return null;
		}

		[NullableContext(2)]
		public W3CTraceparentHeader GetTraceparentHeader()
		{
			return null;
		}

		[NullableContext(2)]
		public TransactionContext ContinueTrace(string traceHeader, string baggageHeader, string name = null, string operation = null)
		{
			return null;
		}

		[NullableContext(2)]
		public TransactionContext ContinueTrace(SentryTraceHeader traceHeader, BaggageHeader baggageHeader, string name = null, string operation = null)
		{
			return null;
		}

		public void StartSession()
		{
		}

		public void PauseSession()
		{
		}

		public void ResumeSession()
		{
		}

		public void EndSession(SessionEndStatus status = SessionEndStatus.Exited)
		{
		}

		public void BindClient(ISentryClient client)
		{
		}

		public bool CaptureEnvelope(Envelope envelope)
		{
			return false;
		}

		[NullableContext(2)]
		public SentryId CaptureEvent([Nullable(1)] SentryEvent evt, Scope scope = null, SentryHint hint = null)
		{
			return default(SentryId);
		}

		public SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Action<Scope> configureScope, [Nullable(2)] SentryHint hint = null)
		{
			result = default(CaptureFeedbackResult);
			return default(SentryId);
		}

		[NullableContext(2)]
		public SentryId CaptureFeedback([Nullable(1)] SentryFeedback feedback, out CaptureFeedbackResult result, Scope scope = null, SentryHint hint = null)
		{
			result = default(CaptureFeedbackResult);
			return default(SentryId);
		}

		public SentryId CaptureEvent(SentryEvent evt, Action<Scope> configureScope)
		{
			return default(SentryId);
		}

		public SentryId CaptureEvent(SentryEvent evt, [Nullable(2)] SentryHint hint, Action<Scope> configureScope)
		{
			return default(SentryId);
		}

		public void CaptureTransaction(SentryTransaction transaction)
		{
		}

		[NullableContext(2)]
		public void CaptureTransaction([Nullable(1)] SentryTransaction transaction, Scope scope, SentryHint hint)
		{
		}

		public void CaptureSession(SessionUpdate sessionUpdate)
		{
		}

		public SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, SentryId? sentryId = null, TimeSpan? duration = null, [Nullable(2)] Scope scope = null, [Nullable(new byte[] { 2, 1 })] Action<SentryMonitorOptions> configureMonitorOptions = null)
		{
			return default(SentryId);
		}

		public Task FlushAsync(TimeSpan timeout)
		{
			return null;
		}

		public void Dispose()
		{
		}
	}
}
