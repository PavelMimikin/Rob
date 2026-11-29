using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry;

[DebuggerDisplay("Message: {Message}, Type: {Type}")]
public sealed class Breadcrumb : ISentryJsonSerializable
{
	private readonly IReadOnlyDictionary<string, string>? _data;

	private readonly string? _message;

	private bool _sendDefaultPii;

	public DateTimeOffset Timestamp { get; }

	public string? Message
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public string? Type { get; }

	public IReadOnlyDictionary<string, string>? Data
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public string? Category { get; }

	public BreadcrumbLevel Level { get; }

	internal void Redact()
	{
	}

	public Breadcrumb(string message, string type, IReadOnlyDictionary<string, string>? data = null, string? category = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal Breadcrumb(DateTimeOffset? timestamp = null, string? message = null, string? type = null, IReadOnlyDictionary<string, string>? data = null, string? category = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static Breadcrumb FromJson(JsonElement json)
	{
		return null;
	}
}
