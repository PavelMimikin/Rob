using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using Sentry.Infrastructure;
using Sentry.Protocol.Envelopes;

namespace Sentry.Extensibility;

[DebuggerStepThrough]
public sealed class HubAdapter : IHub, ISentryClient, ISentryScopeManager
{
	public static readonly HubAdapter Instance;

	public bool IsEnabled
	{
		[DebuggerStepThrough]
		get
		{
			return false;
		}
	}

	public SentryId LastEventId
	{
		[DebuggerStepThrough]
		get
		{
			return default;
		}
	}

	public SentryStructuredLogger Logger
	{
		[DebuggerStepThrough]
		get
		{
			return null;
		}
	}

	public SentryMetricEmitter Metrics
	{
		[DebuggerStepThrough]
		get
		{
			return null;
		}
	}

	public bool IsSessionActive
	{
		[DebuggerStepThrough]
		get
		{
			return false;
		}
	}

	private HubAdapter()
	{
	}

	[DebuggerStepThrough]
	public void ConfigureScope(Action<Scope> configureScope)
	{
	}

	[DebuggerStepThrough]
	public void ConfigureScope<TArg>(Action<Scope, TArg> configureScope, TArg arg) where TArg : notnull
	{
	}

	[DebuggerStepThrough]
	public Task ConfigureScopeAsync(Func<Scope, Task> configureScope)
	{
		return null;
	}

	[DebuggerStepThrough]
	public Task ConfigureScopeAsync<TArg>(Func<Scope, TArg, Task> configureScope, TArg arg) where TArg : notnull
	{
		return null;
	}

	[DebuggerStepThrough]
	public void SetTag(string key, string value)
	{
	}

	[DebuggerStepThrough]
	public void UnsetTag(string key)
	{
	}

	[DebuggerStepThrough]
	public IDisposable PushScope()
	{
		return null;
	}

	[DebuggerStepThrough]
	public IDisposable PushScope<TState>(TState state) where TState : notnull
	{
		return null;
	}

	[DebuggerStepThrough]
	public ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<string, object?> customSamplingContext)
	{
		return null;
	}

	[DebuggerStepThrough]
	internal ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<string, object?> customSamplingContext, DynamicSamplingContext? dynamicSamplingContext)
	{
		return null;
	}

	[DebuggerStepThrough]
	public void BindException(Exception exception, ISpan span)
	{
	}

	[DebuggerStepThrough]
	public ISpan? GetSpan()
	{
		return null;
	}

	[DebuggerStepThrough]
	public SentryTraceHeader? GetTraceHeader()
	{
		return null;
	}

	[DebuggerStepThrough]
	public BaggageHeader? GetBaggage()
	{
		return null;
	}

	[DebuggerStepThrough]
	public W3CTraceparentHeader? GetTraceparentHeader()
	{
		return null;
	}

	[DebuggerStepThrough]
	public TransactionContext? ContinueTrace(string? traceHeader, string? baggageHeader, string? name = null, string? operation = null)
	{
		return null;
	}

	[DebuggerStepThrough]
	public TransactionContext? ContinueTrace(SentryTraceHeader? traceHeader, BaggageHeader? baggageHeader, string? name = null, string? operation = null)
	{
		return null;
	}

	[DebuggerStepThrough]
	public void StartSession()
	{
	}

	[DebuggerStepThrough]
	public void PauseSession()
	{
	}

	[DebuggerStepThrough]
	public void ResumeSession()
	{
	}

	[DebuggerStepThrough]
	public void EndSession(SessionEndStatus status = SessionEndStatus.Exited)
	{
	}

	[DebuggerStepThrough]
	public void BindClient(ISentryClient client)
	{
	}

	[DebuggerStepThrough]
	public void AddBreadcrumb(string message, string? category = null, string? type = null, IDictionary<string, string>? data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
	{
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public void AddBreadcrumb(ISystemClock clock, string message, string? category = null, string? type = null, IDictionary<string, string>? data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
	{
	}

	[DebuggerStepThrough]
	public SentryId CaptureEvent(SentryEvent evt)
	{
		return default;
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public SentryId CaptureEvent(SentryEvent evt, Scope? scope)
	{
		return default;
	}

	public bool CaptureEnvelope(Envelope envelope)
	{
		return false;
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public SentryId CaptureEvent(SentryEvent evt, Scope? scope, SentryHint? hint = null)
	{
		return default;
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Action<Scope> configureScope, SentryHint? hint = null)
	{
		result = default;
		return default;
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Scope? scope = null, SentryHint? hint = null)
	{
		result = default;
		return default;
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public SentryId CaptureEvent(SentryEvent evt, Action<Scope> configureScope)
	{
		return default;
	}

	public SentryId CaptureEvent(SentryEvent evt, SentryHint? hint, Action<Scope> configureScope)
	{
		return default;
	}

	[DebuggerStepThrough]
	public SentryId CaptureException(Exception exception)
	{
		return default;
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public void CaptureTransaction(SentryTransaction transaction)
	{
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public void CaptureTransaction(SentryTransaction transaction, Scope? scope, SentryHint? hint)
	{
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public void CaptureSession(SessionUpdate sessionUpdate)
	{
	}

	public SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, SentryId? sentryId = null, TimeSpan? duration = null, Scope? scope = null, Action<SentryMonitorOptions>? monitorOptions = null)
	{
		return default;
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Task FlushAsync(TimeSpan timeout)
	{
		return null;
	}
}
