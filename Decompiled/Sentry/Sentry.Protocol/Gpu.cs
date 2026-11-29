using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol;

public sealed class Gpu : ISentryJsonSerializable, ICloneable<Gpu>, IUpdatable<Gpu>, IUpdatable
{
	public const string Type = "gpu";

	public string? Name { get; set; }

	public int? Id { get; set; }

	public string? VendorId { get; set; }

	public string? VendorName { get; set; }

	public int? MemorySize { get; set; }

	public string? ApiType { get; set; }

	public bool? MultiThreadedRendering { get; set; }

	public string? Version { get; set; }

	public string? NpotSupport { get; set; }

	public int? MaxTextureSize { get; set; }

	public string? GraphicsShaderLevel { get; set; }

	public bool? SupportsDrawCallInstancing { get; set; }

	public bool? SupportsRayTracing { get; set; }

	public bool? SupportsComputeShaders { get; set; }

	public bool? SupportsGeometryShaders { get; set; }

	internal Gpu Clone()
	{
		return null;
	}

	Gpu ICloneable<Gpu>.Clone()
	{
		return null;
	}

	internal void UpdateFrom(Gpu source)
	{
	}

	void IUpdatable.UpdateFrom(object source)
	{
	}

	void IUpdatable<Gpu>.UpdateFrom(Gpu source)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? _)
	{
	}

	public static Gpu FromJson(JsonElement json)
	{
		return null;
	}
}
