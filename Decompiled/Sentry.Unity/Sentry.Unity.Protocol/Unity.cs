using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Unity.Protocol;

public sealed class Unity : ISentryJsonSerializable
{
	public const string Type = "unity";

	public string? EditorVersion { get; set; }

	public string? InstallMode { get; set; }

	public bool? IsMainThread { get; set; }

	public string? CopyTextureSupport { get; set; }

	public string? RenderingThreadingMode { get; set; }

	public string? TargetFrameRate { get; set; }

	public string? ActiveSceneName { get; set; }

	internal Unity Clone()
	{
		return null;
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static Unity FromJson(JsonElement json)
	{
		return null;
	}

	public string ToJsonString(IDiagnosticLogger? logger = null)
	{
		return null;
	}
}
