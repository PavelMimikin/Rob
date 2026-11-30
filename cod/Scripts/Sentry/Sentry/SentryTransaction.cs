using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;
using Sentry.Protocol;
using Sentry.Protocol.Metrics;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public class SentryTransaction : ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISentryJsonSerializable
	{
		[CompilerGenerated]
		private readonly TransactionNameSource _003CNameSource_003Ek__BackingField;

		[Nullable(new byte[] { 2, 1, 1 })]
		private Dictionary<string, Measurement> _measurements;

		[Nullable(2)]
		private SentryRequest _request;

		private readonly SentryContexts _contexts;

		[Nullable(2)]
		private SentryUser _user;

		[Nullable(new byte[] { 2, 1 })]
		private IReadOnlyList<string> _fingerprint;

		private List<Breadcrumb> _breadcrumbs;

		private Dictionary<string, string> _tags;

		private SentrySpan[] _spans;

		[Nullable(2)]
		private readonly MetricsSummary _metricsSummary;

		public SentryId EventId { get; private set; }

		public SpanId SpanId
		{
			get
			{
				return default(SpanId);
			}
			private set
			{
			}
		}

		[Nullable(2)]
		public string Origin
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			private set
			{
			}
		}

		public SpanId? ParentSpanId
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		public SentryId TraceId
		{
			get
			{
				return default(SentryId);
			}
			private set
			{
			}
		}

		public string Name { get; private set; }

		public TransactionNameSource NameSource
		{
			[CompilerGenerated]
			get
			{
				return _003CNameSource_003Ek__BackingField;
			}
		}

		public bool? IsParentSampled { get; set; }

		[Nullable(2)]
		[field: Nullable(2)]
		public string Platform
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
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

		public DateTimeOffset StartTimestamp { get; private set; }

		public DateTimeOffset? EndTimestamp { get; internal set; }

		public IReadOnlyDictionary<string, Measurement> Measurements
		{
			get
			{
				return null;
			}
		}

		public string Operation
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		[Nullable(2)]
		public string Description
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

		public SpanStatus? Status
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		public bool? IsSampled
		{
			get
			{
				return null;
			}
			internal set
			{
			}
		}

		public double? SampleRate { get; internal set; }

		public SentryLevel? Level { get; set; }

		public SentryRequest Request
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SentryContexts Contexts
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SentryUser User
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
		public string Environment
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		string IEventLike.TransactionName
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

		public SdkVersion Sdk { get; internal set; }

		public IReadOnlyList<string> Fingerprint
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public IReadOnlyCollection<Breadcrumb> Breadcrumbs
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<string, string> Tags
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyCollection<SentrySpan> Spans
		{
			get
			{
				return null;
			}
		}

		public bool IsFinished
		{
			get
			{
				return false;
			}
		}

		[Nullable(2)]
		[field: Nullable(2)]
		internal DynamicSamplingContext DynamicSamplingContext
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		[field: Nullable(2)]
		internal ITransactionProfiler TransactionProfiler
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(new byte[] { 1, 1, 2 })]
		public IReadOnlyDictionary<string, object> Data
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 1, 2 })]
		[Obsolete("Use Data")]
		public IReadOnlyDictionary<string, object> Extra
		{
			get
			{
				return null;
			}
		}

		public void SetMeasurement(string name, Measurement measurement)
		{
		}

		private SentryTransaction(string name, TransactionNameSource nameSource)
		{
		}

		public SentryTransaction(string name, string operation)
		{
		}

		public SentryTransaction(string name, string operation, TransactionNameSource nameSource)
		{
		}

		public SentryTransaction(ITransactionTracer tracer)
		{
		}

		internal static SentrySpan[] FromTracerSpans(ITransactionTracer tracer)
		{
			return null;
		}

		public void AddBreadcrumb(Breadcrumb breadcrumb)
		{
		}

		[Obsolete("Use SetData")]
		public void SetExtra(string key, [Nullable(2)] object value)
		{
		}

		public void SetData(string key, [Nullable(2)] object value)
		{
		}

		public void SetTag(string key, string value)
		{
		}

		public void UnsetTag(string key)
		{
		}

		public SentryTraceHeader GetTraceHeader()
		{
			return null;
		}

		internal void Redact()
		{
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static SentryTransaction FromJson(JsonElement json)
		{
			return null;
		}
	}
}
