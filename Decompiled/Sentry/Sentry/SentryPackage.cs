using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry;

public sealed class SentryPackage : ISentryJsonSerializable
{
	public string Name { get; }

	public string Version { get; }

	public SentryPackage(string name, string version)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static SentryPackage FromJson(JsonElement json)
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}
}
