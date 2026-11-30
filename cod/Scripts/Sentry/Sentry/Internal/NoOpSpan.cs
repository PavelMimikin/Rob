using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Protocol;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class NoOpSpan : ISpan, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, IDisposable
	{
		[CompilerGenerated]
		private static readonly ISpan _003CInstance_003Ek__BackingField;

		public static ISpan Instance
		{
			[CompilerGenerated]
			get
			{
				return _003CInstance_003Ek__BackingField;
			}
		}

		public virtual SpanId SpanId
		{
			get
			{
				return default(SpanId);
			}
		}

		public SpanId? ParentSpanId
		{
			get
			{
				return null;
			}
		}

		public virtual SentryId TraceId
		{
			get
			{
				return default(SentryId);
			}
		}

		public virtual bool? IsSampled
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

		[Nullable(new byte[] { 1, 1, 2 })]
		public IReadOnlyDictionary<string, object> Extra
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

		public DateTimeOffset StartTimestamp
		{
			get
			{
				return default(DateTimeOffset);
			}
		}

		public DateTimeOffset? EndTimestamp
		{
			get
			{
				return null;
			}
		}

		public virtual bool IsFinished
		{
			get
			{
				return false;
			}
		}

		public virtual string Operation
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
			set
			{
			}
		}

		public IReadOnlyDictionary<string, Measurement> Measurements
		{
			get
			{
				return null;
			}
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string Origin
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		protected NoOpSpan()
		{
		}

		public virtual ISpan StartChild(string operation)
		{
			return null;
		}

		public virtual void Finish()
		{
		}

		public virtual void Finish(SpanStatus status)
		{
		}

		public virtual void Finish(Exception exception, SpanStatus status)
		{
		}

		public virtual void Finish(Exception exception)
		{
		}

		public void SetTag(string key, string value)
		{
		}

		public void UnsetTag(string key)
		{
		}

		public void SetExtra(string key, [Nullable(2)] object value)
		{
		}

		public void SetData(string key, [Nullable(2)] object value)
		{
		}

		public virtual SentryTraceHeader GetTraceHeader()
		{
			return null;
		}

		public void SetMeasurement(string name, Measurement measurement)
		{
		}

		public void Dispose()
		{
		}
	}
}
