using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Protocol;

namespace Sentry;

[DebuggerDisplay("SentryLog \\{ Level = {Level}, Message = '{Message}' \\}")]
public sealed class SentryLog
{
	public required DateTimeOffset Timestamp { get; set; }

	public required SentryId TraceId { get; set; }

	public required SentryLogLevel Level { get; set; }

	public required string Message { get; set; }

	public string? Template { get; set; }

	public ImmutableArray<KeyValuePair<string, object>> Parameters
	{
		get;
		set
		{
			field = value;
		}
	}

	public SpanId? SpanId { get; set; }

	internal SentryAttributes Attributes { get; }

	[SetsRequiredMembers]
	internal SentryLog(DateTimeOffset timestamp, SentryId traceId, SentryLogLevel level, string message)
	{
	}

	public bool TryGetAttribute(string key, [NotNullWhen(true)] out object? value)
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

	internal void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}
}
