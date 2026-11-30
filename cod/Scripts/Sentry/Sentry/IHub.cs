using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	public interface IHub : ISentryClient, ISentryScopeManager
	{
		SentryId LastEventId { get; }

		SentryStructuredLogger Logger { get; }

		SentryMetricEmitter Metrics { get; }

		bool IsSessionActive { get; }

		ITransactionTracer StartTransaction(ITransactionContext context, [Nullable(new byte[] { 1, 1, 2 })] IReadOnlyDictionary<string, object> customSamplingContext);

		void BindException(Exception exception, ISpan span);

		[NullableContext(2)]
		ISpan GetSpan();

		[NullableContext(2)]
		SentryTraceHeader GetTraceHeader();

		[NullableContext(2)]
		BaggageHeader GetBaggage();

		[NullableContext(2)]
		W3CTraceparentHeader GetTraceparentHeader();

		[NullableContext(2)]
		TransactionContext ContinueTrace(string traceHeader, string baggageHeader, string name = null, string operation = null);

		[NullableContext(2)]
		TransactionContext ContinueTrace(SentryTraceHeader traceHeader, BaggageHeader baggageHeader, string name = null, string operation = null);

		void StartSession();

		void PauseSession();

		void ResumeSession();

		void EndSession(SessionEndStatus status = SessionEndStatus.Exited);

		SentryId CaptureEvent(SentryEvent evt, Action<Scope> configureScope);

		SentryId CaptureEvent(SentryEvent evt, [Nullable(2)] SentryHint hint, Action<Scope> configureScope);

		SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Action<Scope> configureScope, [Nullable(2)] SentryHint hint = null);
	}
}
