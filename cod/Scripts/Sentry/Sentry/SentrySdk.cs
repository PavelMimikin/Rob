using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Sentry.Infrastructure;
using Sentry.Protocol.Envelopes;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class SentrySdk
	{
		[NullableContext(0)]
		private class DisposeHandle : IDisposable
		{
			[Nullable(1)]
			private IHub _localHub;

			[NullableContext(1)]
			public DisposeHandle(IHub hub)
			{
			}

			public void Dispose()
			{
			}
		}

		internal static IHub CurrentHub;

		[Nullable(2)]
		internal static SentryOptions CurrentOptions
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		public static SentryId LastEventId
		{
			[DebuggerStepThrough]
			get
			{
				return default(SentryId);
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

		public static IDisposable Init([Nullable(2)] string dsn)
		{
			return null;
		}

		public static IDisposable Init([Nullable(new byte[] { 2, 1 })] Action<SentryOptions> configureOptions)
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
		public static IDisposable PushScope<TState>(TState state)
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

		[NullableContext(2)]
		[DebuggerStepThrough]
		public static void AddBreadcrumb([Nullable(1)] string message, string category = null, string type = null, [Nullable(new byte[] { 2, 1, 1 })] IDictionary<string, string> data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
		{
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void AddBreadcrumb(ISystemClock clock, [Nullable(1)] string message, string category = null, string type = null, [Nullable(new byte[] { 2, 1, 1 })] IDictionary<string, string> data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
		{
		}

		[DebuggerStepThrough]
		public static void AddBreadcrumb(Breadcrumb breadcrumb, [Nullable(2)] SentryHint hint = null)
		{
		}

		[DebuggerStepThrough]
		public static void ConfigureScope(Action<Scope> configureScope)
		{
		}

		public static void ConfigureScope<TArg>(Action<Scope, TArg> configureScope, TArg arg)
		{
		}

		[DebuggerStepThrough]
		public static Task ConfigureScopeAsync(Func<Scope, Task> configureScope)
		{
			return null;
		}

		[DebuggerStepThrough]
		public static Task ConfigureScopeAsync<TArg>(Func<Scope, TArg, Task> configureScope, TArg arg)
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

		[NullableContext(2)]
		[DebuggerStepThrough]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static SentryId CaptureEvent([Nullable(1)] SentryEvent evt, Scope scope = null, SentryHint hint = null)
		{
			return default(SentryId);
		}

		[DebuggerStepThrough]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static SentryId CaptureEvent(SentryEvent evt, Action<Scope> configureScope)
		{
			return default(SentryId);
		}

		[DebuggerStepThrough]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static SentryId CaptureEvent(SentryEvent evt, [Nullable(2)] SentryHint hint, Action<Scope> configureScope)
		{
			return default(SentryId);
		}

		[DebuggerStepThrough]
		public static SentryId CaptureException(Exception exception)
		{
			return default(SentryId);
		}

		[DebuggerStepThrough]
		public static SentryId CaptureException(Exception exception, Action<Scope> configureScope)
		{
			return default(SentryId);
		}

		[DebuggerStepThrough]
		public static SentryId CaptureMessage(string message, SentryLevel level = SentryLevel.Info)
		{
			return default(SentryId);
		}

		[DebuggerStepThrough]
		public static SentryId CaptureMessage(string message, Action<Scope> configureScope, SentryLevel level = SentryLevel.Info)
		{
			return default(SentryId);
		}

		[DebuggerStepThrough]
		public static SentryId CaptureFeedback(SentryFeedback feedback, Action<Scope> configureScope, [Nullable(2)] SentryHint hint = null)
		{
			return default(SentryId);
		}

		[DebuggerStepThrough]
		public static SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Action<Scope> configureScope, [Nullable(2)] SentryHint hint = null)
		{
			result = default(CaptureFeedbackResult);
			return default(SentryId);
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public static SentryId CaptureFeedback([Nullable(1)] SentryFeedback feedback, Scope scope = null, SentryHint hint = null)
		{
			return default(SentryId);
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public static SentryId CaptureFeedback([Nullable(1)] SentryFeedback feedback, out CaptureFeedbackResult result, Scope scope = null, SentryHint hint = null)
		{
			result = default(CaptureFeedbackResult);
			return default(SentryId);
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public static SentryId CaptureFeedback([Nullable(1)] string message, string contactEmail = null, string name = null, string replayId = null, string url = null, SentryId? associatedEventId = null, Scope scope = null, SentryHint hint = null)
		{
			return default(SentryId);
		}

		[DebuggerStepThrough]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void CaptureTransaction(SentryTransaction transaction)
		{
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void CaptureTransaction([Nullable(1)] SentryTransaction transaction, Scope scope, SentryHint hint)
		{
		}

		[DebuggerStepThrough]
		public static void CaptureSession(SessionUpdate sessionUpdate)
		{
		}

		[DebuggerStepThrough]
		public static SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, SentryId? sentryId = null, TimeSpan? duration = null, [Nullable(2)] Scope scope = null, [Nullable(new byte[] { 2, 1 })] Action<SentryMonitorOptions> configureMonitorOptions = null)
		{
			return default(SentryId);
		}

		public static ISpan StartSpan(string operation, string description)
		{
			return null;
		}

		[DebuggerStepThrough]
		public static ITransactionTracer StartTransaction(ITransactionContext context, [Nullable(new byte[] { 1, 1, 2 })] IReadOnlyDictionary<string, object> customSamplingContext)
		{
			return null;
		}

		[DebuggerStepThrough]
		internal static ITransactionTracer StartTransaction(ITransactionContext context, [Nullable(new byte[] { 1, 1, 2 })] IReadOnlyDictionary<string, object> customSamplingContext, [Nullable(2)] DynamicSamplingContext dynamicSamplingContext)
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
		public static ITransactionTracer StartTransaction(string name, string operation, [Nullable(2)] string description)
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

		[NullableContext(2)]
		[DebuggerStepThrough]
		public static ITransactionTracer GetTransaction()
		{
			return null;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public static ISpan GetSpan()
		{
			return null;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public static SentryTraceHeader GetTraceHeader()
		{
			return null;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public static BaggageHeader GetBaggage()
		{
			return null;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public static W3CTraceparentHeader GetTraceparentHeader()
		{
			return null;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public static TransactionContext ContinueTrace(string traceHeader, string baggageHeader, string name = null, string operation = null)
		{
			return null;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public static TransactionContext ContinueTrace(SentryTraceHeader traceHeader, BaggageHeader baggageHeader, string name = null, string operation = null)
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
}
