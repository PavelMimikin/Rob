using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol;

public sealed class Runtime : ISentryJsonSerializable, ICloneable<Runtime>, IUpdatable<Runtime>, IUpdatable
{
	public const string Type = "runtime";

	public string? Name { get; set; }

	public string? Version { get; set; }

	public string? RawDescription { get; set; }

	public string? Identifier { get; set; }

	public string? Build { get; set; }

	internal Runtime Clone()
	{
		return null;
	}

	Runtime ICloneable<Runtime>.Clone()
	{
		return null;
	}

	internal void UpdateFrom(Runtime source)
	{
	}

	void IUpdatable.UpdateFrom(object source)
	{
	}

	void IUpdatable<Runtime>.UpdateFrom(Runtime source)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? _)
	{
	}

	public static Runtime FromJson(JsonElement json)
	{
		return null;
	}
}
