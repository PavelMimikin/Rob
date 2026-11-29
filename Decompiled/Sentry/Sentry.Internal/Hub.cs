using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Sentry.Infrastructure;
using Sentry.Protocol.Envelopes;
using Sentry.Protocol.Metrics;

namespace Sentry.Internal;

internal class Hub : IHub, ISentryClient, ISentryScopeManager, IDisposable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CConfigureScopeAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Hub _003C_003E4__this;

		public Func<Scope, Task> configureScope;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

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
	private struct _003CConfigureScopeAsync_003Ed__31<TArg> : IAsyncStateMachine where TArg : notnull
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Hub _003C_003E4__this;

		public Func<Scope, TArg, Task> configureScope;

		public TArg arg;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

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
	private struct _003CFlushAsync_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public Hub _003C_003E4__this;

		public TimeSpan timeout;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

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

	private readonly object _sessionPauseLock;

	private readonly ISystemClock _clock;

	private readonly ISessionManager _sessionManager;

	private readonly SentryOptions _options;

	private readonly ISampleRandHelper _sampleRandHelper;

	private readonly RandomValuesFactory _randomValuesFactory;

	private readonly IReplaySession _replaySession;

	private readonly List<IDisposable> _integrationsToCleanup;

	private readonly BackpressureMonitor? _backpressureMonitor;

	private InterlockedBoolean _isPersistedSessionRecovered;

	private InterlockedBoolean _isEnabled;

	internal ConditionalWeakTable<Exception, ISpan> ExceptionToSpanMap { get; }

	internal IInternalScopeManager ScopeManager { get; }

	public bool IsEnabled => false;

	public bool IsSessionActive => false;

	internal SentryOptions Options => null;

	private Scope CurrentScope => null;

	private ISentryClient CurrentClient => null;

	public SentryId LastEventId => default;

	public SentryStructuredLogger Logger { get; }

	public SentryMetricEmitter Metrics { get; }

	internal Hub(SentryOptions options, ISentryClient? client = null, ISessionManager? sessionManager = null, ISystemClock? clock = null, IInternalScopeManager? scopeManager = null, RandomValuesFactory? randomValuesFactory = null, IReplaySession? replaySession = null, ISampleRandHelper? sampleRandHelper = null, BackpressureMonitor? backpressureMonitor = null)
	{
	}

	public void ConfigureScope(Action<Scope> configureScope)
	{
	}

	public void ConfigureScope<TArg>(Action<Scope, TArg> configureScope, TArg arg) where TArg : notnull
	{
	}

	[AsyncStateMachine(typeof(_003CConfigureScopeAsync_003Ed__30))]
	public Task ConfigureScopeAsync(Func<Scope, Task> configureScope)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CConfigureScopeAsync_003Ed__31<>))]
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

	public void RestoreScope(Scope savedScope)
	{
	}

	public void BindClient(ISentryClient client)
	{
	}

	public ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<string, object?> customSamplingContext)
	{
		return null;
	}

	internal ITransactionTracer StartTransaction(ITransactionContext context, IReadOnlyDictionary<string, object?> customSamplingContext, DynamicSamplingContext? dynamicSamplingContext)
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

	public SentryTraceHeader GetTraceHeader()
	{
		return null;
	}

	public BaggageHeader GetBaggage()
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

	internal bool ShouldContinueTrace(BaggageHeader? baggageHeader)
	{
		return false;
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

	private void EndSession(DateTimeOffset timestamp, SessionEndStatus status)
	{
	}

	public void EndSession(SessionEndStatus status = SessionEndStatus.Exited)
	{
	}

	private ISpan GetLinkedSpan(SentryEvent evt)
	{
		return null;
	}

	private void ApplyTraceContextToEvent(SentryEvent evt, ISpan span)
	{
	}

	private void ApplyTraceContextToEvent(SentryEvent evt, SentryPropagationContext propagationContext)
	{
	}

	private void ApplyTraceContextToEvent(SentryEvent evt, IExternalPropagationContext propagationContext)
	{
	}

	public bool CaptureEnvelope(Envelope envelope)
	{
		return false;
	}

	private void AddBreadcrumbForException(SentryEvent evt, Scope scope)
	{
	}

	public SentryId CaptureEvent(SentryEvent evt, Action<Scope> configureScope)
	{
		return default;
	}

	public SentryId CaptureEvent(SentryEvent evt, SentryHint? hint, Action<Scope> configureScope)
	{
		return default;
	}

	public SentryId CaptureEvent(SentryEvent evt, Scope? scope = null, SentryHint? hint = null)
	{
		return default;
	}

	private SentryId CaptureEvent(SentryEvent evt, SentryHint? hint, Scope scope)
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

	public void CaptureTransaction(SentryTransaction transaction)
	{
	}

	public void CaptureTransaction(SentryTransaction transaction, Scope? scope, SentryHint? hint)
	{
	}

	public void CaptureMetrics(IEnumerable<Metric> metrics)
	{
	}

	public void CaptureCodeLocations(CodeLocations codeLocations)
	{
	}

	public void CaptureSession(SessionUpdate sessionUpdate)
	{
	}

	public SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, SentryId? sentryId = null, TimeSpan? duration = null, Scope? scope = null, Action<SentryMonitorOptions>? configureMonitorOptions = null)
	{
		return default;
	}

	internal bool CaptureAttachment(SentryId eventId, SentryAttachment attachment)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CFlushAsync_003Ed__72))]
	public Task FlushAsync(TimeSpan timeout)
	{
		return null;
	}

	public void Dispose()
	{
	}
}
