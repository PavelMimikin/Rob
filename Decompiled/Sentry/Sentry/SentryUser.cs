using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry;

public sealed class SentryUser : ISentryJsonSerializable
{
	private string? _id;

	private string? _username;

	private string? _email;

	private string? _ipAddress;

	private IDictionary<string, string>? _other;

	internal Action<SentryUser>? PropertyChanged { get; set; }

	public string? Id
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string? Username
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string? Email
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string? IpAddress
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public IDictionary<string, string> Other
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public SentryUser Clone()
	{
		return null;
	}

	internal void CopyTo(SentryUser? user)
	{
	}

	internal bool HasAnyData()
	{
		return false;
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? _)
	{
	}

	public static SentryUser FromJson(JsonElement json)
	{
		return null;
	}
}
