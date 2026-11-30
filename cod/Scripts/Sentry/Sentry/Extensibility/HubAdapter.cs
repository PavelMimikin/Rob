using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Sentry.Infrastructure;
using Sentry.Protocol.Envelopes;

namespace Sentry.Extensibility
{
	[NullableContext(1)]
	[Nullable(0)]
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
				return default(SentryId);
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
		public void ConfigureScope<TArg>(Action<Scope, TArg> configureScope, TArg arg)
		{
		}

		[DebuggerStepThrough]
		public Task ConfigureScopeAsync(Func<Scope, Task> configureScope)
		{
			return null;
		}

		[DebuggerStepThrough]
		public Task ConfigureScopeAsync<TArg>(Func<Scope, TArg, Task> configureScope, TArg arg)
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
		public IDisposable PushScope<TState>(TState state)
		{
			return null;
		}

		[DebuggerStepThrough]
		public ITransactionTracer StartTransaction(ITransactionContext context, [Nullable(new byte[] { 1, 1, 2 })] IReadOnlyDictionary<string, object> customSamplingContext)
		{
			return null;
		}

		[DebuggerStepThrough]
		internal ITransactionTracer StartTransaction(ITransactionContext context, [Nullable(new byte[] { 1, 1, 2 })] IReadOnlyDictionary<string, object> customSamplingContext, [Nullable(2)] DynamicSamplingContext dynamicSamplingContext)
		{
			return null;
		}

		[DebuggerStepThrough]
		public void BindException(Exception exception, ISpan span)
		{
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public ISpan GetSpan()
		{
			return null;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public SentryTraceHeader GetTraceHeader()
		{
			return null;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public BaggageHeader GetBaggage()
		{
			return null;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public W3CTraceparentHeader GetTraceparentHeader()
		{
			return null;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public TransactionContext ContinueTrace(string traceHeader, string baggageHeader, string name = null, string operation = null)
		{
			return null;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public TransactionContext ContinueTrace(SentryTraceHeader traceHeader, BaggageHeader baggageHeader, string name = null, string operation = null)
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

		[NullableContext(2)]
		[DebuggerStepThrough]
		public void AddBreadcrumb([Nullable(1)] string message, string category = null, string type = null, [Nullable(new byte[] { 2, 1, 1 })] IDictionary<string, string> data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
		{
		}

		[DebuggerStepThrough]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddBreadcrumb(ISystemClock clock, string message, [Nullable(2)] string category = null, [Nullable(2)] string type = null, [Nullable(new byte[] { 2, 1, 1 })] IDictionary<string, string> data = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
		{
		}

		[DebuggerStepThrough]
		public SentryId CaptureEvent(SentryEvent evt)
		{
			return default(SentryId);
		}

		[DebuggerStepThrough]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SentryId CaptureEvent(SentryEvent evt, [Nullable(2)] Scope scope)
		{
			return default(SentryId);
		}

		public bool CaptureEnvelope(Envelope envelope)
		{
			return false;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SentryId CaptureEvent([Nullable(1)] SentryEvent evt, Scope scope, SentryHint hint = null)
		{
			return default(SentryId);
		}

		[DebuggerStepThrough]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SentryId CaptureFeedback(SentryFeedback feedback, out CaptureFeedbackResult result, Action<Scope> configureScope, [Nullable(2)] SentryHint hint = null)
		{
			result = default(CaptureFeedbackResult);
			return default(SentryId);
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SentryId CaptureFeedback([Nullable(1)] SentryFeedback feedback, out CaptureFeedbackResult result, Scope scope = null, SentryHint hint = null)
		{
			result = default(CaptureFeedbackResult);
			return default(SentryId);
		}

		[DebuggerStepThrough]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SentryId CaptureEvent(SentryEvent evt, Action<Scope> configureScope)
		{
			return default(SentryId);
		}

		public SentryId CaptureEvent(SentryEvent evt, [Nullable(2)] SentryHint hint, Action<Scope> configureScope)
		{
			return default(SentryId);
		}

		[DebuggerStepThrough]
		public SentryId CaptureException(Exception exception)
		{
			return default(SentryId);
		}

		[DebuggerStepThrough]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void CaptureTransaction(SentryTransaction transaction)
		{
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void CaptureTransaction([Nullable(1)] SentryTransaction transaction, Scope scope, SentryHint hint)
		{
		}

		[DebuggerStepThrough]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void CaptureSession(SessionUpdate sessionUpdate)
		{
		}

		public SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, SentryId? sentryId = null, TimeSpan? duration = null, [Nullable(2)] Scope scope = null, [Nullable(new byte[] { 2, 1 })] Action<SentryMonitorOptions> monitorOptions = null)
		{
			return default(SentryId);
		}

		[DebuggerStepThrough]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Task FlushAsync(TimeSpan timeout)
		{
			return null;
		}
	}
}
