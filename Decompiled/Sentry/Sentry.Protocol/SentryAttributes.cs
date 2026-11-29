using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol;

internal class SentryAttributes : Dictionary<string, SentryAttribute>, ISentryJsonSerializable
{
	public SentryAttributes()
	{
	}

	public SentryAttributes(int capacity)
	{
	}

	public bool TryGetAttribute<TAttribute>(string key, [MaybeNullWhen(false)] out TAttribute value) where TAttribute : notnull
	{
		value = default;
		return false;
	}

	public void SetAttribute<TAttribute>(string key, TAttribute value) where TAttribute : notnull
	{
	}

	internal void SetAttribute(string key, string value)
	{
	}

	internal void SetAttribute(string key, char value)
	{
	}

	internal void SetAttribute(string key, int value)
	{
	}

	internal void SetDefaultAttributes(SentryOptions options, SdkVersion sdk)
	{
	}

	internal void SetAttributes(IEnumerable<KeyValuePair<string, object>>? attributes)
	{
	}

	internal void SetAttributes(ReadOnlySpan<KeyValuePair<string, object>> attributes)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}
}
