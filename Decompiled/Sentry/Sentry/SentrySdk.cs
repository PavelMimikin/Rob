using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using Sentry.Infrastructure;
using Sentry.Protocol.Envelopes;

namespace Sentry;

internal static class SentrySdk
{
	private class DisposeHandle : IDisposable
	{
		private IHub _localHub;

		public DisposeHandle(IHub hub)
		{
		}

		public void Dispose()
		{
		}
	}

	internal static IHub CurrentHub;

	internal static SentryOptions? CurrentOptions => null;

	public static SentryId LastEventId
	{
		[DebuggerStepThrough]
		get
		{
			return default;
		}
	}

	public static bool IsEnabled
	{
		[DebuggerStepThrough]
		get
		{
			return false;
		}
	}

	public static SentryStructuredLogger Logger
	{
		[DebuggerStepThrough]
		get
		{
			return null;
		}
	}

	public static SentryMetricEmitter Metrics
	{
		[DebuggerStepThrough]
		get
		{
			return null;
		}
	}

	public static bool IsSessionActive
	{
		[DebuggerStepThrough]
		get
		{
			return false;
		}
	}

	internal static IHub InitHub(SentryOptions options)
	{
		return null;
	}

	private static void LogWarningIfProfilingMisconfigured(SentryOptions options, string info)
	{
	}

	public static IDisposable Init()
	{
		return null;
	}

	public static IDisposable Init(string? dsn)
	{
		return null;
	}

	public static IDisposable Init(Action<SentryOptions>? configureOptions)
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static IDisposable Init(SentryOptions options)
	{
		return null;
	}

	internal static IDisposable UseHub(IHub hub)
	{
		return null;
	}

	[DebuggerStepThrough]
	public static void Flush()
	{
	}

	[DebuggerStepThrough]
	public static void Flush(TimeSpan timeout)
	{
	}

	[DebuggerStepThrough]
	public static Task FlushAsync()
	{
		return null;
	}

	[DebuggerStepThrough]
	public static Task FlushAsync(TimeSpan timeout)
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void Close()
	{
	}

	[DebuggerStepThrough]
	public static IDisposable PushScope<TState>(TState state) where TState : notnull
	{
		return null;
	}

	[DebuggerStepThrough]
	public static IDisposable PushScope()
	{
		return null;
	}

	[DebuggerStepThrough]
	public static void BindClient(ISentryClient client)
	{
	}

	[DebuggerStepThrough]
	public static void AddBreadcrumb(string message, string? category = null, string? type = null, IDictionary<string, string>? data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
	{
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void AddBreadcrumb(ISystemClock? clock, string message, string? category = null, string? type = null, IDictionary<string, string>? data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
	{
	}

	[DebuggerStepThrough]
	public static void AddBreadcrumb(Breadcrumb breadcrumb, SentryHint? hint = null)
	{
	}

	[DebuggerStepThrough]
	public static void ConfigureScope(Action<Scope> configureScope)
	{
	}

	public static void ConfigureScope<TArg>(Action<Scope, TArg> configureScope, TArg arg) where TArg : notnull
	{
	}

	[DebuggerStepThrough]
	public static Task ConfigureScopeAsync(Func<Scope, Task> configureScope)
	{
		return null;
	}

	[DebuggerStepThrough]
	public static Task ConfigureScopeAsync<TArg>(Func<Scope, TArg, Task> configureScope, TArg arg) where TArg : notnull
	{
		return null;
	}

	[DebuggerStepThrough]
	public static void SetTag(string key, string value)
	{
	}

	[DebuggerStepThrough]
	public static void UnsetTag(string key)
	{
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static bool CaptureEnvelope(Envelope envelope)
	{
		return false;
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static SentryId CaptureEvent(SentryEvent evt, Scope? scope = null, SentryHint? hint = null)
	{
		return default;
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static SentryId CaptureEvent(SentryEvent evt, Action<Scope> configureScope)
	{
		return default;
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static SentryId CaptureEvent(SentryEvent evt, SentryHint? hint, Action<Scope> configureScope)
	{
		return default;
	}

	[DebuggerStepThrough]
	public static SentryId CaptureException(Exception exception)
	{
		return default;
	}

	[DebuggerStepThrough]
	public static SentryId CaptureException(Exception exception, Action<Scope> configureScope)
	{
		return default;
	}

	[DebuggerStepThrough]
	public static SentryId CaptureMessage(string message, SentryLevel level = SentryLevel.Info)
	{
		return default;
	}

	[DebuggerStepThrough]
	public static SentryId CaptureMessage(string message, Action<Scope> configureScope, SentryLevel level = SentryLevel.Info)
	{
		return default;
	}

	[DebuggerStepThrough]
	public static SentryId CaptureFeedback(SentryFeedback feedback, Action<Scope> configureScope, SentryHint? hint = null)
	{
		return default;
	}

	[DebuggerStepThrough]
	public static SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Action<Scope> configureScope, SentryHint? hint = null)
	{
		result = default;
		return default;
	}

	[DebuggerStepThrough]
	public static SentryId CaptureFeedback(SentryFeedback feedback, Scope? scope = null, SentryHint? hint = null)
	{
		return default;
	}

	[DebuggerStepThrough]
	public static SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Scope? scope = null, SentryHint? hint = null)
	{
		result = default;
		return default;
	}

	[DebuggerStepThrough]
	public static SentryId CaptureFeedback(string message, string? contactEmail = null, string? name = null, string? replayId = null, string? url = null, SentryId? associatedEventId = null, Scope? scope = null, SentryHint? hint = null)
	{
		return default;
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void CaptureTransaction(SentryTransaction transaction)
	{
	}

	[DebuggerStepThrough]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void CaptureTransaction(SentryTransaction transaction, Scope? scope, SentryHint? hint)
	{
	}

	[DebuggerStepThrough]
	public static void CaptureSession(SessionUpdate sessionUpdate)
	{
	}

	[DebuggerStepThrough]
	public static SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, SentryId? sentryId = null, TimeSpan? duration = null, Scope? scope = null, Action<SentryMonitorOptions>? configureMonitorOptions = null)
	{
		return default;
	}

	public static ISpan StartSpan(string operation, string description)
	{
		return null;
	}

	[DebuggerStepThrough]
	public static ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<string, object?> customSamplingContext)
	{
		return null;
	}

	[DebuggerStepThrough]
	internal static ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<string, object?> customSamplingContext, DynamicSamplingContext? dynamicSamplingContext)
	{
		return null;
	}

	[DebuggerStepThrough]
	public static ITransactionTracer StartTransaction(ITransactionContext context)
	{
		return null;
	}

	[DebuggerStepThrough]
	public static ITransactionTracer StartTransaction(string name, string operation)
	{
		return null;
	}

	[DebuggerStepThrough]
	public static ITransactionTracer StartTransaction(string name, string operation, string? description)
	{
		return null;
	}

	[DebuggerStepThrough]
	public static ITransactionTracer StartTransaction(string name, string operation, SentryTraceHeader traceHeader)
	{
		return null;
	}

	[DebuggerStepThrough]
	public static void BindException(Exception exception, ISpan span)
	{
	}

	[DebuggerStepThrough]
	public static ITransactionTracer? GetTransaction()
	{
		return null;
	}

	[DebuggerStepThrough]
	public static ISpan? GetSpan()
	{
		return null;
	}

	[DebuggerStepThrough]
	public static SentryTraceHeader? GetTraceHeader()
	{
		return null;
	}

	[DebuggerStepThrough]
	public static BaggageHeader? GetBaggage()
	{
		return null;
	}

	[DebuggerStepThrough]
	public static W3CTraceparentHeader? GetTraceparentHeader()
	{
		return null;
	}

	[DebuggerStepThrough]
	public static TransactionContext? ContinueTrace(string? traceHeader, string? baggageHeader, string? name = null, string? operation = null)
	{
		return null;
	}

	[DebuggerStepThrough]
	public static TransactionContext? ContinueTrace(SentryTraceHeader? traceHeader, BaggageHeader? baggageHeader, string? name = null, string? operation = null)
	{
		return null;
	}

	[DebuggerStepThrough]
	public static void StartSession()
	{
	}

	[DebuggerStepThrough]
	public static void EndSession(SessionEndStatus status = SessionEndStatus.Exited)
	{
	}

	[DebuggerStepThrough]
	public static void PauseSession()
	{
	}

	[DebuggerStepThrough]
	public static void ResumeSession()
	{
	}

	[Obsolete("WARNING: This method deliberately causes a crash, and should not be used in a real application.")]
	public static void CauseCrash(CrashType crashType)
	{
	}
}
