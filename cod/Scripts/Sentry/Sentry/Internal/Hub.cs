using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Sentry.Infrastructure;
using Sentry.Protocol.Envelopes;
using Sentry.Protocol.Metrics;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class Hub : IHub, ISentryClient, ISentryScopeManager, IDisposable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CConfigureScopeAsync_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public Hub _003C_003E4__this;

			[Nullable(new byte[] { 0, 1, 1 })]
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
		private struct _003CConfigureScopeAsync_003Ed__31<TArg> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public Hub _003C_003E4__this;

			[Nullable(new byte[] { 0, 1, 0, 1 })]
			public Func<Scope, TArg, Task> configureScope;

			[Nullable(0)]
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
		private struct _003CFlushAsync_003Ed__72 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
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
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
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

		[Nullable(2)]
		private readonly BackpressureMonitor _backpressureMonitor;

		private InterlockedBoolean _isPersistedSessionRecovered;

		[CompilerGenerated]
		private readonly ConditionalWeakTable<Exception, ISpan> _003CExceptionToSpanMap_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInternalScopeManager _003CScopeManager_003Ek__BackingField;

		private InterlockedBoolean _isEnabled;

		[CompilerGenerated]
		private readonly SentryStructuredLogger _003CLogger_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SentryMetricEmitter _003CMetrics_003Ek__BackingField;

		internal ConditionalWeakTable<Exception, ISpan> ExceptionToSpanMap
		{
			[CompilerGenerated]
			get
			{
				return _003CExceptionToSpanMap_003Ek__BackingField;
			}
		}

		internal IInternalScopeManager ScopeManager
		{
			[CompilerGenerated]
			get
			{
				return _003CScopeManager_003Ek__BackingField;
			}
		}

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

		internal SentryOptions Options
		{
			get
			{
				return null;
			}
		}

		private Scope CurrentScope
		{
			get
			{
				return null;
			}
		}

		private ISentryClient CurrentClient
		{
			get
			{
				return null;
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
			[CompilerGenerated]
			get
			{
				return _003CLogger_003Ek__BackingField;
			}
		}

		public SentryMetricEmitter Metrics
		{
			[CompilerGenerated]
			get
			{
				return _003CMetrics_003Ek__BackingField;
			}
		}

		[NullableContext(2)]
		internal Hub([Nullable(1)] SentryOptions options, ISentryClient client = null, ISessionManager sessionManager = null, ISystemClock clock = null, IInternalScopeManager scopeManager = null, RandomValuesFactory randomValuesFactory = null, IReplaySession replaySession = null, ISampleRandHelper sampleRandHelper = null, BackpressureMonitor backpressureMonitor = null)
		{
		}

		public void ConfigureScope(Action<Scope> configureScope)
		{
		}

		public void ConfigureScope<TArg>(Action<Scope, TArg> configureScope, TArg arg)
		{
		}

		[AsyncStateMachine(typeof(_003CConfigureScopeAsync_003Ed__30))]
		public Task ConfigureScopeAsync(Func<Scope, Task> configureScope)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CConfigureScopeAsync_003Ed__31<>))]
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

		public void RestoreScope(Scope savedScope)
		{
		}

		public void BindClient(ISentryClient client)
		{
		}

		public ITransactionTracer StartTransaction(ITransactionContext context, [Nullable(new byte[] { 1, 1, 2 })] IReadOnlyDictionary<string, object> customSamplingContext)
		{
			return null;
		}

		internal ITransactionTracer StartTransaction(ITransactionContext context, [Nullable(new byte[] { 1, 1, 2 })] IReadOnlyDictionary<string, object> customSamplingContext, [Nullable(2)] DynamicSamplingContext dynamicSamplingContext)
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

		public SentryTraceHeader GetTraceHeader()
		{
			return null;
		}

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

		[NullableContext(2)]
		internal bool ShouldContinueTrace(BaggageHeader baggageHeader)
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
			return default(SentryId);
		}

		public SentryId CaptureEvent(SentryEvent evt, [Nullable(2)] SentryHint hint, Action<Scope> configureScope)
		{
			return default(SentryId);
		}

		[NullableContext(2)]
		public SentryId CaptureEvent([Nullable(1)] SentryEvent evt, Scope scope = null, SentryHint hint = null)
		{
			return default(SentryId);
		}

		private SentryId CaptureEvent(SentryEvent evt, [Nullable(2)] SentryHint hint, Scope scope)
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

		public void CaptureTransaction(SentryTransaction transaction)
		{
		}

		[NullableContext(2)]
		public void CaptureTransaction([Nullable(1)] SentryTransaction transaction, Scope scope, SentryHint hint)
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

		public SentryId CaptureCheckIn(string monitorSlug, CheckInStatus status, SentryId? sentryId = null, TimeSpan? duration = null, [Nullable(2)] Scope scope = null, [Nullable(new byte[] { 2, 1 })] Action<SentryMonitorOptions> configureMonitorOptions = null)
		{
			return default(SentryId);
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
}
