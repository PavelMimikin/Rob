using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol
{
	[NullableContext(1)]
	[Nullable(new byte[] { 0, 1 })]
	internal class SentryAttributes : Dictionary<string, SentryAttribute>, ISentryJsonSerializable
	{
		public SentryAttributes()
		{
		}

		public SentryAttributes(int capacity)
		{
		}

		public bool TryGetAttribute<TAttribute>(string key, [MaybeNullWhen(false)] out TAttribute value)
		{
			value = default(TAttribute);
			return false;
		}

		public void SetAttribute<TAttribute>(string key, TAttribute value)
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

		internal void SetAttributes([Nullable(new byte[] { 2, 0, 1, 1 })] IEnumerable<KeyValuePair<string, object>> attributes)
		{
		}

		internal void SetAttributes([Nullable(new byte[] { 0, 0, 1, 1 })] ReadOnlySpan<KeyValuePair<string, object>> attributes)
		{
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}
	}
}
