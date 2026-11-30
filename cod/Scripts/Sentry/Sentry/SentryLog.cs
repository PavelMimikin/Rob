using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Protocol;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	[RequiredMember]
	[DebuggerDisplay("SentryLog \\{ Level = {Level}, Message = '{Message}' \\}")]
	public sealed class SentryLog
	{
		[Nullable(new byte[] { 0, 0, 1, 1 })]
		[CompilerGenerated]
		private readonly System.Collections.Immutable.ImmutableArray<KeyValuePair<string, object>> _003CParameters_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SentryAttributes _003CAttributes_003Ek__BackingField;

		[RequiredMember]
		public DateTimeOffset Timestamp { get; set; }

		[RequiredMember]
		public SentryId TraceId { get; set; }

		[RequiredMember]
		public SentryLogLevel Level { get; set; }

		[RequiredMember]
		public string Message { get; set; }

		[Nullable(2)]
		[field: Nullable(2)]
		public string Template
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(new byte[] { 0, 0, 1, 1 })]
		public System.Collections.Immutable.ImmutableArray<KeyValuePair<string, object>> Parameters
		{
			[CompilerGenerated]
			get
			{
				return _003CParameters_003Ek__BackingField;
			}
			[param: Nullable(new byte[] { 0, 0, 1, 1 })]
			set
			{
				_003CParameters_003Ek__BackingField = value;
			}
		}

		public SpanId? SpanId { get; set; }

		internal SentryAttributes Attributes
		{
			[CompilerGenerated]
			get
			{
				return _003CAttributes_003Ek__BackingField;
			}
		}

		[SetsRequiredMembers]
		internal SentryLog(DateTimeOffset timestamp, SentryId traceId, SentryLogLevel level, string message)
		{
		}

		public bool TryGetAttribute(string key, [Nullable(2)][NotNullWhen(true)] out object value)
		{
			value = null;
			return false;
		}

		public void SetAttribute(string key, object value)
		{
		}

		internal void SetDefaultAttributes(SentryOptions options, SdkVersion sdk)
		{
		}

		internal void SetOrigin(string origin)
		{
		}

		internal void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}
	}
}
