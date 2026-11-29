using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Protocol;

namespace Sentry;

[DebuggerDisplay("{GetType().Name,nq}: {EventId,nq}")]
public sealed class SentryEvent : IEventLike, IHasTags, IHasExtra, ISentryJsonSerializable
{
	internal enum ExceptionType
	{
		None,
		Handled,
		UnhandledTerminal,
		UnhandledNonTerminal
	}

	private IDictionary<string, string>? _modules;

	private DebugMeta? _debugMeta;

	private SentryRequest? _request;

	private readonly SentryContexts _contexts;

	private SentryUser? _user;

	private IReadOnlyList<string>? _fingerprint;

	private List<Breadcrumb>? _breadcrumbs;

	private Dictionary<string, object?>? _extra;

	private Dictionary<string, string>? _tags;

	internal bool IsCaptured { get; set; }

	public Exception? Exception { get; }

	public SentryId EventId { get; }

	public DateTimeOffset Timestamp { get; }

	public SentryMessage? Message { get; set; }

	public string? Logger { get; set; }

	public string? Platform { get; set; }

	public string? ServerName { get; set; }

	public string? Release { get; set; }

	public string? Distribution { get; set; }

	internal SentryValues<SentryException>? SentryExceptionValues { get; set; }

	public IEnumerable<SentryException>? SentryExceptions
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private SentryValues<SentryThread>? SentryThreadValues { get; set; }

	public IEnumerable<SentryThread>? SentryThreads
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public List<DebugImage>? DebugImages
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public IDictionary<string, string> Modules => null;

	public SentryLevel? Level { get; set; }

	public string? TransactionName { get; set; }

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

	public string? Environment { get; set; }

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

	public IReadOnlyCollection<Breadcrumb> Breadcrumbs => null;

	public IReadOnlyDictionary<string, object?> Extra => null;

	public IReadOnlyDictionary<string, string> Tags => null;

	internal DynamicSamplingContext? DynamicSamplingContext { get; set; }

	internal ExceptionType GetExceptionType()
	{
		return ExceptionType.None;
	}

	private bool HasException()
	{
		return false;
	}

	private bool HasUnhandledException()
	{
		return false;
	}

	private bool HasUnhandledNonTerminalException()
	{
		return false;
	}

	public SentryEvent()
	{
	}

	public SentryEvent(Exception? exception)
	{
	}

	internal SentryEvent(Exception? exception = null, DateTimeOffset? timestamp = null, SentryId eventId = default(SentryId))
	{
	}

	public void AddBreadcrumb(Breadcrumb breadcrumb)
	{
	}

	public void SetExtra(string key, object? value)
	{
	}

	public void SetTag(string key, string value)
	{
	}

	public void UnsetTag(string key)
	{
	}

	internal void Redact()
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static SentryEvent FromJson(JsonElement json)
	{
		return null;
	}

	private static SentryLevel? SafeLevelFromJson(JsonElement json)
	{
		return null;
	}

	internal static SentryEvent FromJson(JsonElement json, Exception? exception)
	{
		return null;
	}
}
