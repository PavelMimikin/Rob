using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol
{
	[NullableContext(1)]
	[Nullable(0)]
	public class Trace : ITraceContext, ISentryJsonSerializable, ICloneable<Trace>, IUpdatable<Trace>, IUpdatable
	{
		public const string Type = "trace";

		[Nullable(2)]
		private string _origin;

		[Nullable(new byte[] { 1, 1, 2 })]
		private ConcurrentDictionary<string, object> _data;

		public SpanId SpanId { get; set; }

		public SpanId? ParentSpanId { get; set; }

		public SentryId TraceId { get; set; }

		public string Operation { get; set; }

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

		[Nullable(new byte[] { 1, 1, 2 })]
		public IReadOnlyDictionary<string, object> Data
		{
			get
			{
				return null;
			}
		}

		public void SetData(string key, [Nullable(2)] object value)
		{
		}

		internal Trace Clone()
		{
			return null;
		}

		Trace ICloneable<Trace>.Clone()
		{
			return null;
		}

		internal void UpdateFrom(Trace source)
		{
		}

		void IUpdatable.UpdateFrom(object source)
		{
		}

		void IUpdatable<Trace>.UpdateFrom(Trace source)
		{
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static Trace FromJson(JsonElement json)
		{
			return null;
		}
	}
}
