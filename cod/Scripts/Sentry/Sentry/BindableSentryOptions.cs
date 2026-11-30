using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Net;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	internal class BindableSentryOptions
	{
		public bool? IsGlobalModeEnabled { get; set; }

		public bool? EnableScopeSync { get; set; }

		public bool? EnableBackpressureHandling { get; set; }

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public List<string> TagFilters
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		public bool? SendDefaultPii { get; set; }

		public bool? IsEnvironmentUser { get; set; }

		public string ServerName { get; set; }

		public bool? AttachStacktrace { get; set; }

		public int? MaxBreadcrumbs { get; set; }

		public float? SampleRate { get; set; }

		public string Release { get; set; }

		public string Distribution { get; set; }

		public string Environment { get; set; }

		public string Dsn { get; set; }

		public bool? EnableLogs { get; set; }

		public bool? EnableMetrics { get; set; }

		public int? MaxQueueItems { get; set; }

		public int? MaxCacheItems { get; set; }

		public TimeSpan? ShutdownTimeout { get; set; }

		public TimeSpan? FlushTimeout { get; set; }

		public DecompressionMethods? DecompressionMethods { get; set; }

		public CompressionLevel? RequestBodyCompressionLevel { get; set; }

		public bool? RequestBodyCompressionBuffered { get; set; }

		public bool? SendClientReports { get; set; }

		public bool? Debug { get; set; }

		public SentryLevel? DiagnosticLevel { get; set; }

		public ReportAssembliesMode? ReportAssembliesMode { get; set; }

		public DeduplicateMode? DeduplicateMode { get; set; }

		public string CacheDirectoryPath { get; set; }

		public bool? CaptureFailedRequests { get; set; }

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public List<string> FailedRequestTargets
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		public List<int> TraceIgnoreStatusCodes { get; set; }

		public bool? DisableFileWrite { get; set; }

		public TimeSpan? InitCacheFlushTimeout { get; set; }

		[Nullable(new byte[] { 2, 1, 1 })]
		[field: Nullable(new byte[] { 2, 1, 1 })]
		public Dictionary<string, string> DefaultTags
		{
			get; [param: Nullable(new byte[] { 2, 1, 1 })]
			set;
		}

		public bool? EnableTracing { get; set; }

		public double? TracesSampleRate { get; set; }

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public List<string> TracePropagationTargets
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		public bool? PropagateTraceparent { get; set; }

		public bool? StrictTraceContinuation { get; set; }

		public string OrgId { get; set; }

		public double? ProfilesSampleRate { get; set; }

		public StackTraceMode? StackTraceMode { get; set; }

		public long? MaxAttachmentSize { get; set; }

		public StartupTimeDetectionMode? DetectStartupTime { get; set; }

		public TimeSpan? AutoSessionTrackingInterval { get; set; }

		public bool? AutoSessionTracking { get; set; }

		public bool? UseAsyncFileIO { get; set; }

		public bool? DisableSentryHttpMessageHandler { get; set; }

		public bool? JsonPreserveReferences { get; set; }

		public bool? EnableSpotlight { get; set; }

		public string SpotlightUrl { get; set; }

		[NullableContext(1)]
		public void ApplyTo(SentryOptions options)
		{
		}
	}
}
