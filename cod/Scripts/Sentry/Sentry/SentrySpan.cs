using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Protocol;
using Sentry.Protocol.Metrics;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public class SentrySpan : ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ISentryJsonSerializable
	{
		[Nullable(new byte[] { 2, 1, 1 })]
		private Dictionary<string, Measurement> _measurements;

		[Nullable(new byte[] { 2, 1, 1 })]
		private Dictionary<string, string> _tags;

		[Nullable(2)]
		private readonly MetricsSummary _metricsSummary;

		[Nullable(new byte[] { 2, 1, 2 })]
		private Dictionary<string, object> _data;

		[Nullable(2)]
		private string _origin;

		public SpanId SpanId { get; private set; }

		public SpanId? ParentSpanId { get; private set; }

		public SentryId TraceId { get; private set; }

		public DateTimeOffset StartTimestamp { get; private set; }

		public DateTimeOffset? EndTimestamp { get; private set; }

		public bool IsFinished
		{
			get
			{
				return false;
			}
		}

		public IReadOnlyDictionary<string, Measurement> Measurements
		{
			get
			{
				return null;
			}
		}

		public string Operation { get; set; }

		[Nullable(2)]
		[field: Nullable(2)]
		public string Description
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		public SpanStatus? Status { get; set; }

		public bool? IsSampled { get; internal set; }

		public IReadOnlyDictionary<string, string> Tags
		{
			get
			{
				return null;
			}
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

		[Nullable(2)]
		public string Origin
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			internal set
			{
			}
		}

		public void SetMeasurement(string name, Measurement measurement)
		{
		}

		public void SetTag(string key, string value)
		{
		}

		public void UnsetTag(string key)
		{
		}

		public void SetData(string key, [Nullable(2)] object value)
		{
		}

		[Obsolete("Use SetData")]
		public void SetExtra(string key, [Nullable(2)] object value)
		{
		}

		public SentrySpan(SpanId? parentSpanId, string operation)
		{
		}

		public SentrySpan(ISpan tracer)
		{
		}

		public SentryTraceHeader GetTraceHeader()
		{
			return null;
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static SentrySpan FromJson(JsonElement json)
		{
			return null;
		}

		internal void Redact()
		{
		}
	}
}
