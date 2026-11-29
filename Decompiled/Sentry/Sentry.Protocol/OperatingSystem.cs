using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol;

public sealed class OperatingSystem : ISentryJsonSerializable, ICloneable<OperatingSystem>, IUpdatable<OperatingSystem>, IUpdatable
{
	public const string Type = "os";

	public string? Name { get; set; }

	public string? Version { get; set; }

	public string? RawDescription { get; set; }

	public string? Build { get; set; }

	public string? KernelVersion { get; set; }

	public bool? Rooted { get; set; }

	internal OperatingSystem Clone()
	{
		return null;
	}

	OperatingSystem ICloneable<OperatingSystem>.Clone()
	{
		return null;
	}

	internal void UpdateFrom(OperatingSystem source)
	{
	}

	void IUpdatable.UpdateFrom(object source)
	{
	}

	void IUpdatable<OperatingSystem>.UpdateFrom(OperatingSystem source)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? _)
	{
	}

	public static OperatingSystem FromJson(JsonElement json)
	{
		return null;
	}
}
