using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Sentry.Extensibility;
using Sentry.Http;
using Sentry.Integrations;
using Sentry.Internal;
using Sentry.Internal.ScopeStack;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public class SentryOptions
	{
		[NullableContext(0)]
		[Flags]
		internal enum DefaultIntegrations
		{
			AutoSessionTrackingIntegration = 1,
			AppDomainUnhandledExceptionIntegration = 2,
			AppDomainProcessExitIntegration = 4,
			UnobservedTaskExceptionIntegration = 8,
			GlobalRootScopeIntegration = 0x100
		}

		[CompilerGenerated]
		private sealed class _003Cget_Integrations_003Ed__66 : IEnumerable<ISdkIntegration>, IEnumerable, IEnumerator<ISdkIntegration>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ISdkIntegration _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			[Nullable(0)]
			public SentryOptions _003C_003E4__this;

			[Nullable(new byte[] { 0, 1 })]
			private List<ISdkIntegration>.Enumerator _003C_003E7__wrap1;

			ISdkIntegration IEnumerator<ISdkIntegration>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003Cget_Integrations_003Ed__66(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<ISdkIntegration> IEnumerable<ISdkIntegration>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[Nullable(new byte[] { 2, 1, 1 })]
		private Dictionary<string, string> _defaultTags;

		private const RegexOptions DefaultRegexOptions = RegexOptions.Compiled | RegexOptions.CultureInvariant;

		[Nullable(new byte[] { 1, 2 })]
		private readonly Lazy<string> _lazyInstallationId;

		private bool? _isGlobalModeEnabled;

		private Lazy<IClientReportRecorder> _clientReportRecorder;

		private Lazy<ISentryStackTraceFactory> _sentryStackTraceFactory;

		[CompilerGenerated]
		private readonly int _003CSentryVersion_003Ek__BackingField;

		private DefaultIntegrations _defaultIntegrations;

		private float? _sampleRate;

		[Nullable(2)]
		private string _dsn;

		[Nullable(2)]
		internal Dsn _parsedDsn;

		private readonly Lazy<string> _sentryBaseUrl;

		[Nullable(new byte[] { 2, 1, 1, 2 })]
		private Func<SentryEvent, SentryHint, SentryEvent> _beforeSend;

		[Nullable(new byte[] { 2, 1, 1, 2 })]
		private Func<SentryTransaction, SentryHint, SentryTransaction> _beforeSendTransaction;

		[Nullable(new byte[] { 2, 1, 1, 2 })]
		private Func<Breadcrumb, SentryHint, Breadcrumb> _beforeBreadcrumb;

		[Nullable(new byte[] { 2, 1, 2 })]
		private Func<SentryLog, SentryLog> _beforeSendLog;

		[Nullable(new byte[] { 2, 1, 2 })]
		private Func<SentryMetric, SentryMetric> _beforeSendMetric;

		private int _maxQueueItems;

		private int _maxCacheItems;

		private bool _debug;

		[Nullable(2)]
		private IDiagnosticLogger _diagnosticLogger;

		private Lazy<IList<StringOrRegex>> _failedRequestTargets;

		[Nullable(2)]
		private IFileSystem _fileSystem;

		private double? _tracesSampleRate;

		private double? _profilesSampleRate;

		private IList<StringOrRegex> _tracePropagationTargets;

		private StackTraceMode? _stackTraceMode;

		private readonly List<ISdkIntegration> _integrations;

		[Nullable(2)]
		[field: Nullable(2)]
		internal IScopeStackContainer ScopeStackContainer
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		internal string InstallationId
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		public bool IsGlobalModeEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public IScopeObserver ScopeObserver
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		public bool EnableScopeSync { get; set; }

		public bool EnableBackpressureHandling { get; set; }

		[Nullable(2)]
		[field: Nullable(2)]
		public ITransport Transport
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		internal IClientReportRecorder ClientReportRecorder
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal ISentryStackTraceFactory SentryStackTraceFactory
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal int SentryVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CSentryVersion_003Ek__BackingField;
			}
		}

		[TupleElementNames(new string[] { "Type", "Lazy" })]
		[Nullable(new byte[] { 1, 0, 1, 1, 1 })]
		[field: TupleElementNames(new string[] { "Type", "Lazy" })]
		[field: Nullable(new byte[] { 1, 0, 1, 1, 1 })]
		internal List<ValueTuple<Type, Lazy<ISentryEventExceptionProcessor>>> ExceptionProcessors
		{
			get; [param: TupleElementNames(new string[] { "Type", "Lazy" })]
			[param: Nullable(new byte[] { 1, 0, 1, 1, 1 })]
			set;
		}

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		internal List<ISentryTransactionProcessor> TransactionProcessors
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		[TupleElementNames(new string[] { "Type", "Lazy" })]
		[Nullable(new byte[] { 1, 0, 1, 1, 1 })]
		[field: TupleElementNames(new string[] { "Type", "Lazy" })]
		[field: Nullable(new byte[] { 1, 0, 1, 1, 1 })]
		internal List<ValueTuple<Type, Lazy<ISentryEventProcessor>>> EventProcessors
		{
			get; [param: TupleElementNames(new string[] { "Type", "Lazy" })]
			[param: Nullable(new byte[] { 1, 0, 1, 1, 1 })]
			set;
		}

		internal List<Func<IEnumerable<ISentryEventProcessor>>> EventProcessorsProviders { get; set; }

		internal List<Func<IEnumerable<ISentryTransactionProcessor>>> TransactionProcessorsProviders { get; set; }

		internal List<Func<IEnumerable<ISentryEventExceptionProcessor>>> ExceptionProcessorsProviders { get; set; }

		internal IEnumerable<ISdkIntegration> Integrations
		{
			[IteratorStateMachine(typeof(_003Cget_Integrations_003Ed__66))]
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		internal List<IExceptionFilter> ExceptionFilters
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		public IList<StringOrRegex> TagFilters { get; set; }

		[Nullable(2)]
		[field: Nullable(2)]
		public IBackgroundWorker BackgroundWorker
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		[field: Nullable(2)]
		internal ISentryHttpClientFactory SentryHttpClientFactory
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		public ISentryScopeStateProcessor SentryScopeStateProcessor { get; set; }

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		internal List<StringOrRegex> InAppExclude
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		internal List<StringOrRegex> InAppInclude
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		public bool SendDefaultPii { get; set; }

		public bool IsEnvironmentUser { get; set; }

		[Nullable(2)]
		[field: Nullable(2)]
		public string ServerName
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		public bool AttachStacktrace { get; set; }

		public int MaxBreadcrumbs { get; set; }

		public float? SampleRate
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string Release
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string Distribution
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string Environment
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		public string Dsn
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			set
			{
			}
		}

		internal Dsn ParsedDsn
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 2, 1, 1, 2 })]
		internal Func<SentryEvent, SentryHint, SentryEvent> BeforeSendInternal
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 2, 1, 1, 2 })]
		internal Func<SentryTransaction, SentryHint, SentryTransaction> BeforeSendTransactionInternal
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 2, 1, 1, 2 })]
		internal Func<Breadcrumb, SentryHint, Breadcrumb> BeforeBreadcrumbInternal
		{
			get
			{
				return null;
			}
		}

		public bool EnableLogs { get; set; }

		[Nullable(new byte[] { 2, 1, 2 })]
		internal Func<SentryLog, SentryLog> BeforeSendLogInternal
		{
			get
			{
				return null;
			}
		}

		public bool EnableMetrics { get; set; }

		[Nullable(new byte[] { 2, 1, 2 })]
		internal Func<SentryMetric, SentryMetric> BeforeSendMetricInternal
		{
			get
			{
				return null;
			}
		}

		public int MaxQueueItems
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int MaxCacheItems
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public TimeSpan ShutdownTimeout { get; set; }

		public TimeSpan FlushTimeout { get; set; }

		public DecompressionMethods DecompressionMethods { get; set; }

		public CompressionLevel RequestBodyCompressionLevel { get; set; }

		public bool RequestBodyCompressionBuffered { get; set; }

		public bool SendClientReports { get; set; }

		[Nullable(2)]
		[field: Nullable(2)]
		public IWebProxy HttpProxy
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public Func<HttpMessageHandler> CreateHttpMessageHandler
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public Action<HttpClient> ConfigureClient
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		public bool Debug
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public SentryLevel DiagnosticLevel { get; set; }

		[Nullable(2)]
		public IDiagnosticLogger DiagnosticLogger
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			set
			{
			}
		}

		public ReportAssembliesMode ReportAssembliesMode { get; set; }

		public DeduplicateMode DeduplicateMode { get; set; }

		[Nullable(2)]
		[field: Nullable(2)]
		public string CacheDirectoryPath
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		public bool CaptureFailedRequests { get; set; }

		public IList<HttpStatusCodeRange> FailedRequestStatusCodes { get; set; }

		public IList<HttpStatusCodeRange> TraceIgnoreStatusCodes { get; set; }

		public IList<StringOrRegex> FailedRequestTargets
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal IFileSystem FileSystem
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool DisableFileWrite { get; set; }

		public TimeSpan InitCacheFlushTimeout { get; set; }

		public Dictionary<string, string> DefaultTags
		{
			get
			{
				return null;
			}
			internal set
			{
			}
		}

		internal bool IsPerformanceMonitoringEnabled
		{
			get
			{
				return false;
			}
		}

		internal bool IsProfilingEnabled
		{
			get
			{
				return false;
			}
		}

		public double? TracesSampleRate
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public double? ProfilesSampleRate
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public Func<TransactionSamplingContext, double?> TracesSampler
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		public IList<StringOrRegex> TracePropagationTargets
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool PropagateTraceparent { get; set; }

		public bool StrictTraceContinuation { get; set; }

		[Nullable(2)]
		[field: Nullable(2)]
		public string OrgId
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		[field: Nullable(2)]
		internal ITransactionProfilerFactory TransactionProfilerFactory
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		public StackTraceMode StackTraceMode
		{
			get
			{
				return StackTraceMode.Original;
			}
			set
			{
			}
		}

		public long MaxAttachmentSize { get; set; }

		public StartupTimeDetectionMode DetectStartupTime { get; set; }

		public TimeSpan AutoSessionTrackingInterval { get; set; }

		public bool AutoSessionTracking { get; set; }

		public bool UseAsyncFileIO { get; set; }

		[Nullable(2)]
		[field: Nullable(2)]
		public Func<bool> CrashedLastRun
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		internal Instrumenter Instrumenter { get; set; }

		internal bool DisableSentryTracing { get; set; }

		[Nullable(2)]
		[field: Nullable(2)]
		internal IExternalPropagationContext ExternalPropagationContext
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		public bool DisableSentryHttpMessageHandler { get; set; }

		public bool JsonPreserveReferences
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[Nullable(2)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[field: Nullable(2)]
		public INetworkStatusListener NetworkStatusListener
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(new byte[] { 2, 1, 2 })]
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[field: Nullable(new byte[] { 2, 1, 2 })]
		public Func<string, System.Reflection.PortableExecutable.PEReader> AssemblyReader
		{
			get; [param: Nullable(new byte[] { 2, 1, 2 })]
			set;
		}

		public string SpotlightUrl { get; set; }

		public bool EnableSpotlight { get; set; }

		internal SettingLocator SettingLocator { get; set; }

		internal bool InitNativeSdks { get; set; }

		internal List<Action<IHub>> PostInitCallbacks { get; set; }

		internal HttpClient GetHttpClient()
		{
			return null;
		}

		internal HttpRequestMessage CreateHttpRequest(HttpContent content)
		{
			return null;
		}

		[NullableContext(2)]
		internal string GetEffectiveOrgId()
		{
			return null;
		}

		[NullableContext(2)]
		internal bool IsSentryRequest(string requestUri)
		{
			return false;
		}

		[NullableContext(2)]
		internal bool IsSentryRequest(Uri requestUri)
		{
			return false;
		}

		public void SetBeforeSend([Nullable(new byte[] { 1, 1, 1, 2 })] Func<SentryEvent, SentryHint, SentryEvent> beforeSend)
		{
		}

		public void SetBeforeSend([Nullable(new byte[] { 1, 1, 2 })] Func<SentryEvent, SentryEvent> beforeSend)
		{
		}

		public void SetBeforeSendTransaction([Nullable(new byte[] { 1, 1, 1, 2 })] Func<SentryTransaction, SentryHint, SentryTransaction> beforeSendTransaction)
		{
		}

		public void SetBeforeSendTransaction([Nullable(new byte[] { 1, 1, 2 })] Func<SentryTransaction, SentryTransaction> beforeSendTransaction)
		{
		}

		public void SetBeforeBreadcrumb([Nullable(new byte[] { 1, 1, 1, 2 })] Func<Breadcrumb, SentryHint, Breadcrumb> beforeBreadcrumb)
		{
		}

		public void SetBeforeBreadcrumb([Nullable(new byte[] { 1, 1, 2 })] Func<Breadcrumb, Breadcrumb> beforeBreadcrumb)
		{
		}

		public void SetBeforeSendLog([Nullable(new byte[] { 1, 1, 2 })] Func<SentryLog, SentryLog> beforeSendLog)
		{
		}

		public void SetBeforeSendMetric([Nullable(new byte[] { 1, 1, 2 })] Func<SentryMetric, SentryMetric> beforeSendMetric)
		{
		}

		public void AddJsonConverter(JsonConverter converter)
		{
		}

		public void AddJsonSerializerContext<T>(Func<JsonSerializerOptions, T> contextBuilder) where T : JsonSerializerContext
		{
		}

		public void AddIntegration(ISdkIntegration integration)
		{
		}

		[NullableContext(0)]
		public void RemoveIntegration<TIntegration>() where TIntegration : ISdkIntegration
		{
		}

		public void AddExceptionFilter(IExceptionFilter exceptionFilter)
		{
		}

		[NullableContext(0)]
		public void RemoveExceptionFilter<TFilter>() where TFilter : IExceptionFilter
		{
		}

		[NullableContext(0)]
		public void AddExceptionFilterForType<TException>() where TException : Exception
		{
		}

		public void AddInAppExclude(string prefix)
		{
		}

		public void AddInAppExclude(Regex regex)
		{
		}

		public void AddInAppExcludeRegex(string pattern)
		{
		}

		public void AddInAppInclude(string prefix)
		{
		}

		public void AddInAppInclude(Regex regex)
		{
		}

		public void AddInAppIncludeRegex(string pattern)
		{
		}

		public void AddExceptionProcessor(ISentryEventExceptionProcessor processor)
		{
		}

		public void AddExceptionProcessors(IEnumerable<ISentryEventExceptionProcessor> processors)
		{
		}

		public void AddEventProcessor(ISentryEventProcessor processor)
		{
		}

		public void AddEventProcessors(IEnumerable<ISentryEventProcessor> processors)
		{
		}

		[NullableContext(0)]
		public void RemoveEventProcessor<TProcessor>() where TProcessor : ISentryEventProcessor
		{
		}

		public void AddEventProcessorProvider(Func<IEnumerable<ISentryEventProcessor>> processorProvider)
		{
		}

		public void AddTransactionProcessor(ISentryTransactionProcessor processor)
		{
		}

		public void AddTransactionProcessors(IEnumerable<ISentryTransactionProcessor> processors)
		{
		}

		[NullableContext(0)]
		public void RemoveTransactionProcessor<TProcessor>() where TProcessor : ISentryTransactionProcessor
		{
		}

		public void AddTransactionProcessorProvider(Func<IEnumerable<ISentryTransactionProcessor>> processorProvider)
		{
		}

		public void AddExceptionProcessorProvider(Func<IEnumerable<ISentryEventExceptionProcessor>> processorProvider)
		{
		}

		public IEnumerable<ISentryEventProcessor> GetAllEventProcessors()
		{
			return null;
		}

		public IEnumerable<ISentryTransactionProcessor> GetAllTransactionProcessors()
		{
			return null;
		}

		public IEnumerable<ISentryEventExceptionProcessor> GetAllExceptionProcessors()
		{
			return null;
		}

		public SentryOptions UseStackTraceFactory(ISentryStackTraceFactory sentryStackTraceFactory)
		{
			return null;
		}

		public void ApplyDefaultTags(IHasTags hasTags)
		{
		}

		public void DisableDuplicateEventDetection()
		{
		}

		public void DisableAppDomainUnhandledExceptionCapture()
		{
		}

		public void DisableUnobservedTaskExceptionCapture()
		{
		}

		public void DisableAppDomainProcessExitFlush()
		{
		}

		[NullableContext(2)]
		internal bool HasIntegration<TIntegration>()
		{
			return false;
		}

		internal void RemoveDefaultIntegration(DefaultIntegrations defaultIntegrations)
		{
		}

		internal void SetupLogging()
		{
		}

		internal void LogDiagnosticWarning()
		{
		}

		[NullableContext(2)]
		internal string TryGetDsnSpecificCacheDirectoryPath()
		{
			return null;
		}

		[NullableContext(2)]
		internal string TryGetProcessSpecificCacheDirectoryPath()
		{
			return null;
		}

		internal static List<StringOrRegex> GetDefaultInAppExclude()
		{
			return null;
		}
	}
}
