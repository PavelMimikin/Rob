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

namespace Sentry;

public class SentryOptions
{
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

		public SentryOptions _003C_003E4__this;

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

	private Dictionary<string, string>? _defaultTags;

	private const RegexOptions DefaultRegexOptions = RegexOptions.Compiled | RegexOptions.CultureInvariant;

	private readonly Lazy<string?> _lazyInstallationId;

	private bool? _isGlobalModeEnabled;

	private Lazy<IClientReportRecorder> _clientReportRecorder;

	private Lazy<ISentryStackTraceFactory> _sentryStackTraceFactory;

	private DefaultIntegrations _defaultIntegrations;

	private float? _sampleRate;

	private string? _dsn;

	internal Dsn? _parsedDsn;

	private readonly Lazy<string> _sentryBaseUrl;

	private Func<SentryEvent, SentryHint, SentryEvent?>? _beforeSend;

	private Func<SentryTransaction, SentryHint, SentryTransaction?>? _beforeSendTransaction;

	private Func<Breadcrumb, SentryHint, Breadcrumb?>? _beforeBreadcrumb;

	private Func<SentryLog, SentryLog?>? _beforeSendLog;

	private Func<SentryMetric, SentryMetric?>? _beforeSendMetric;

	private int _maxQueueItems;

	private int _maxCacheItems;

	private bool _debug;

	private IDiagnosticLogger? _diagnosticLogger;

	private Lazy<IList<StringOrRegex>> _failedRequestTargets;

	private IFileSystem? _fileSystem;

	private double? _tracesSampleRate;

	private double? _profilesSampleRate;

	private IList<StringOrRegex> _tracePropagationTargets;

	private StackTraceMode? _stackTraceMode;

	private readonly List<ISdkIntegration> _integrations;

	internal IScopeStackContainer? ScopeStackContainer { get; set; }

	internal string? InstallationId => null;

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

	public IScopeObserver? ScopeObserver { get; set; }

	public bool EnableScopeSync { get; set; }

	public bool EnableBackpressureHandling { get; set; }

	public ITransport? Transport { get; set; }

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

	internal int SentryVersion { get; }

	internal List<(Type Type, Lazy<ISentryEventExceptionProcessor> Lazy)> ExceptionProcessors { get; set; }

	internal List<ISentryTransactionProcessor>? TransactionProcessors { get; set; }

	internal List<(Type Type, Lazy<ISentryEventProcessor> Lazy)> EventProcessors { get; set; }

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

	internal List<IExceptionFilter>? ExceptionFilters { get; set; }

	public IList<StringOrRegex> TagFilters { get; set; }

	public IBackgroundWorker? BackgroundWorker { get; set; }

	internal ISentryHttpClientFactory? SentryHttpClientFactory { get; set; }

	public ISentryScopeStateProcessor SentryScopeStateProcessor { get; set; }

	internal List<StringOrRegex>? InAppExclude { get; set; }

	internal List<StringOrRegex>? InAppInclude { get; set; }

	public bool SendDefaultPii { get; set; }

	public bool IsEnvironmentUser { get; set; }

	public string? ServerName { get; set; }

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

	public string? Release { get; set; }

	public string? Distribution { get; set; }

	public string? Environment { get; set; }

	public string? Dsn
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal Dsn ParsedDsn => null;

	internal Func<SentryEvent, SentryHint, SentryEvent?>? BeforeSendInternal => null;

	internal Func<SentryTransaction, SentryHint, SentryTransaction?>? BeforeSendTransactionInternal => null;

	internal Func<Breadcrumb, SentryHint, Breadcrumb?>? BeforeBreadcrumbInternal => null;

	public bool EnableLogs { get; set; }

	internal Func<SentryLog, SentryLog?>? BeforeSendLogInternal => null;

	public bool EnableMetrics { get; set; }

	internal Func<SentryMetric, SentryMetric?>? BeforeSendMetricInternal => null;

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

	public IWebProxy? HttpProxy { get; set; }

	public Func<HttpMessageHandler>? CreateHttpMessageHandler { get; set; }

	public Action<HttpClient>? ConfigureClient { get; set; }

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

	public IDiagnosticLogger? DiagnosticLogger
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public ReportAssembliesMode ReportAssembliesMode { get; set; }

	public DeduplicateMode DeduplicateMode { get; set; }

	public string? CacheDirectoryPath { get; set; }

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

	internal bool IsPerformanceMonitoringEnabled => false;

	internal bool IsProfilingEnabled => false;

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

	public Func<TransactionSamplingContext, double?>? TracesSampler { get; set; }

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

	public string? OrgId { get; set; }

	internal ITransactionProfilerFactory? TransactionProfilerFactory { get; set; }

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

	public Func<bool>? CrashedLastRun { get; set; }

	internal Instrumenter Instrumenter { get; set; }

	internal bool DisableSentryTracing { get; set; }

	internal IExternalPropagationContext? ExternalPropagationContext { get; set; }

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

	[EditorBrowsable(EditorBrowsableState.Never)]
	public INetworkStatusListener? NetworkStatusListener { get; set; }

	[CLSCompliant(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public Func<string, PEReader?>? AssemblyReader { get; set; }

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

	internal string? GetEffectiveOrgId()
	{
		return null;
	}

	internal bool IsSentryRequest(string? requestUri)
	{
		return false;
	}

	internal bool IsSentryRequest(Uri? requestUri)
	{
		return false;
	}

	public void SetBeforeSend(Func<SentryEvent, SentryHint, SentryEvent?> beforeSend)
	{
	}

	public void SetBeforeSend(Func<SentryEvent, SentryEvent?> beforeSend)
	{
	}

	public void SetBeforeSendTransaction(Func<SentryTransaction, SentryHint, SentryTransaction?> beforeSendTransaction)
	{
	}

	public void SetBeforeSendTransaction(Func<SentryTransaction, SentryTransaction?> beforeSendTransaction)
	{
	}

	public void SetBeforeBreadcrumb(Func<Breadcrumb, SentryHint, Breadcrumb?> beforeBreadcrumb)
	{
	}

	public void SetBeforeBreadcrumb(Func<Breadcrumb, Breadcrumb?> beforeBreadcrumb)
	{
	}

	public void SetBeforeSendLog(Func<SentryLog, SentryLog?> beforeSendLog)
	{
	}

	public void SetBeforeSendMetric(Func<SentryMetric, SentryMetric?> beforeSendMetric)
	{
	}

	public void AddJsonConverter(JsonConverter converter)
	{
	}

	public void AddJsonSerializerContext<T>(Func<JsonSerializerOptions, T> contextBuilder) where T : notnull, JsonSerializerContext
	{
	}

	public void AddIntegration(ISdkIntegration integration)
	{
	}

	public void RemoveIntegration<TIntegration>() where TIntegration : ISdkIntegration
	{
	}

	public void AddExceptionFilter(IExceptionFilter exceptionFilter)
	{
	}

	public void RemoveExceptionFilter<TFilter>() where TFilter : IExceptionFilter
	{
	}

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

	internal string? TryGetDsnSpecificCacheDirectoryPath()
	{
		return null;
	}

	internal string? TryGetProcessSpecificCacheDirectoryPath()
	{
		return null;
	}

	internal static List<StringOrRegex> GetDefaultInAppExclude()
	{
		return null;
	}
}
