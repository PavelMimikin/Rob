using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Sentry.Protocol.Envelopes;

namespace Sentry.Extensibility;

public class DisabledHub : IHub, ISentryClient, ISentryScopeManager, IDisposable
{
	public static readonly DisabledHub Instance;

	public bool IsEnabled => false;

	public bool IsSessionActive => false;

	public SentryId LastEventId => default;

	public SentryStructuredLogger Logger => null;

	public SentryMetricEmitter Metrics => null;

	private DisabledHub()
	{
	}

	public void ConfigureScope(Action<Scope> configureScope)
	{
	}

	public void ConfigureScope<TArg>(Action<Scope, TArg> configureScope, TArg arg) where TArg : notnull
	{
	}

	public Task ConfigureScopeAsync(Func<Scope, Task> configureScope)
	{
		return null;
	}

	public Task ConfigureScopeAsync<TArg>(Func<Scope, TArg, Task> configureScope, TArg arg) where TArg : notnull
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

	public IDisposable PushScope<TState>(TState state) where TState : notnull
	{
		return null;
	}

	public ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<string, object?> customSamplingContext)
	{
		return null;
	}

	public void BindException(Exception exception, ISpan span)
	{
	}

	public ISpan? GetSpan()
	{
		return null;
	}

	public SentryTraceHeader? GetTraceHeader()
	{
		return null;
	}

	public BaggageHeader? GetBaggage()
	{
		return null;
	}

	public W3CTraceparentHeader? GetTraceparentHeader()
	{
		return null;
	}

	public TransactionContext? ContinueTrace(string? traceHeader, string? baggageHeader, string? name = null, string? operation = null)
	{
		return null;
	}

	public TransactionContext? ContinueTrace(SentryTraceHeader? traceHeader, BaggageHeader? baggageHeader, string? name = null, string? operation = null)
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

	public SentryId CaptureEvent(SentryEvent evt, Scope? scope = null, SentryHint? hint = null)
	{
		return default;
	}

	public SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Action<Scope> configureScope, SentryHint? hint = null)
	{
		result = default;
		return default;
	}

	public SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Scope? scope = null, SentryHint? hint = null)
	{
		result = default;
		return default;
	}

	public SentryId CaptureEvent(SentryEvent evt, Action<Scope> configureScope)
	{
		return default;
	}

	public SentryId CaptureEvent(SentryEvent evt, SentryHint? hint, Action<Scope> configureScope)
	{
		return default;
	}

	public void CaptureTransaction(SentryTransaction transaction)
	{
	}

	public void CaptureTransaction(SentryTransaction transaction, Scope? scope, SentryHint? hint)
	{
	}

	public void CaptureSession(SessionUpdate sessionUpdate)
	{
	}

	public SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, SentryId? sentryId = null, TimeSpan? duration = null, Scope? scope = null, Action<SentryMonitorOptions>? configureMonitorOptions = null)
	{
		return default;
	}

	public Task FlushAsync(TimeSpan timeout)
	{
		return null;
	}

	public void Dispose()
	{
	}
}
