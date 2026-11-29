using System;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol;

public sealed class App : ISentryJsonSerializable, ICloneable<App>, IUpdatable<App>, IUpdatable
{
	public const string Type = "app";

	public string? Identifier { get; set; }

	public DateTimeOffset? StartTime { get; set; }

	public string? Hash { get; set; }

	public string? BuildType { get; set; }

	public string? Name { get; set; }

	public string? Version { get; set; }

	public string? Build { get; set; }

	public long? Memory { get; set; }

	public bool? InForeground { get; set; }

	internal App Clone()
	{
		return null;
	}

	App ICloneable<App>.Clone()
	{
		return null;
	}

	internal void UpdateFrom(App source)
	{
	}

	void IUpdatable.UpdateFrom(object source)
	{
	}

	void IUpdatable<App>.UpdateFrom(App source)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? _)
	{
	}

	public static App FromJson(JsonElement json)
	{
		return null;
	}
}
