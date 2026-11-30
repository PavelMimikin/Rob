using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Infrastructure;
using Sentry.Protocol;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	[RequiredMember]
	[DebuggerDisplay("SentryMetric \\{ Type = {Type}, Name = '{Name}', Value = {Value} \\}")]
	public abstract class SentryMetric
	{
		[CompilerGenerated]
		private readonly SentryAttributes _003CAttributes_003Ek__BackingField;

		[RequiredMember]
		public DateTimeOffset Timestamp { get; set; }

		[RequiredMember]
		public SentryId TraceId { get; set; }

		[RequiredMember]
		public SentryMetricType Type { get; set; }

		[RequiredMember]
		public string Name { get; set; }

		internal abstract object Value { get; }

		public SpanId? SpanId { get; set; }

		[Nullable(2)]
		[field: Nullable(2)]
		public string Unit
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		internal SentryAttributes Attributes
		{
			[CompilerGenerated]
			get
			{
				return _003CAttributes_003Ek__BackingField;
			}
		}

		[SetsRequiredMembers]
		protected SentryMetric(DateTimeOffset timestamp, SentryId traceId, SentryMetricType type, string name)
		{
		}

		[NullableContext(0)]
		public abstract bool TryGetValue<TValue>(out TValue value) where TValue : struct;

		public bool TryGetAttribute<TAttribute>(string key, [MaybeNullWhen(false)] out TAttribute value)
		{
			value = default(TAttribute);
			return false;
		}

		public void SetAttribute<TAttribute>(string key, TAttribute value)
		{
		}

		internal void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		protected abstract void WriteMetricValueTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger);

		private static SentryMetric<T> CreateCore<T>(IHub hub, SentryOptions options, ISystemClock clock, SentryMetricType type, string name, [Nullable(0)] T value, [Nullable(2)] string unit, [Nullable(2)] Scope scope) where T : struct
		{
			return null;
		}

		internal static SentryMetric<T> Create<T>(IHub hub, SentryOptions options, ISystemClock clock, SentryMetricType type, string name, [Nullable(0)] T value, [Nullable(2)] string unit, [Nullable(new byte[] { 2, 0, 1, 1 })] IEnumerable<KeyValuePair<string, object>> attributes, [Nullable(2)] Scope scope) where T : struct
		{
			return null;
		}

		internal static SentryMetric<T> Create<T>(IHub hub, SentryOptions options, ISystemClock clock, SentryMetricType type, string name, [Nullable(0)] T value, [Nullable(2)] string unit, [Nullable(new byte[] { 0, 0, 1, 1 })] ReadOnlySpan<KeyValuePair<string, object>> attributes, [Nullable(2)] Scope scope) where T : struct
		{
			return null;
		}

		[NullableContext(0)]
		private static bool IsSupported<T>() where T : struct
		{
			return false;
		}

		internal static bool IsSupported(Type valueType)
		{
			return false;
		}
	}
	internal sealed class SentryMetric<T> : SentryMetric where T : struct
	{
		private readonly T _value;

		[Nullable(1)]
		internal override object Value
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		[SetsRequiredMembers]
		internal SentryMetric(DateTimeOffset timestamp, SentryId traceId, SentryMetricType type, [Nullable(1)] string name, T value)
			: base(default(DateTimeOffset), default(SentryId), SentryMetricType.Counter, null)
		{
		}

		public override bool TryGetValue<TValue>(out TValue value)
		{
			value = default(TValue);
			return false;
		}

		[NullableContext(1)]
		protected override void WriteMetricValueTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}
	}
}
