using System;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol;

public sealed class Device : ISentryJsonSerializable, ICloneable<Device>, IUpdatable<Device>, IUpdatable
{
	public const string Type = "device";

	public TimeZoneInfo? Timezone { get; set; }

	public string? Name { get; set; }

	public string? Manufacturer { get; set; }

	public string? Brand { get; set; }

	public string? Family { get; set; }

	public string? Model { get; set; }

	public string? ModelId { get; set; }

	public string? Architecture { get; set; }

	public float? BatteryLevel { get; set; }

	public bool? IsCharging { get; set; }

	public bool? IsOnline { get; set; }

	public DeviceOrientation? Orientation { get; set; }

	public bool? Simulator { get; set; }

	public long? MemorySize { get; set; }

	public long? FreeMemory { get; set; }

	public long? UsableMemory { get; set; }

	public bool? LowMemory { get; set; }

	public long? StorageSize { get; set; }

	public long? FreeStorage { get; set; }

	public long? ExternalStorageSize { get; set; }

	public long? ExternalFreeStorage { get; set; }

	public string? ScreenResolution { get; set; }

	public float? ScreenDensity { get; set; }

	public int? ScreenDpi { get; set; }

	public DateTimeOffset? BootTime { get; set; }

	public int? ProcessorCount { get; set; }

	public string? CpuDescription { get; set; }

	public float? ProcessorFrequency { get; set; }

	public string? DeviceType { get; set; }

	public string? BatteryStatus { get; set; }

	public string? DeviceUniqueIdentifier { get; set; }

	public bool? SupportsVibration { get; set; }

	public bool? SupportsAccelerometer { get; set; }

	public bool? SupportsGyroscope { get; set; }

	public bool? SupportsAudio { get; set; }

	public bool? SupportsLocationService { get; set; }

	internal Device Clone()
	{
		return null;
	}

	Device ICloneable<Device>.Clone()
	{
		return null;
	}

	internal void UpdateFrom(Device source)
	{
	}

	void IUpdatable.UpdateFrom(object source)
	{
	}

	void IUpdatable<Device>.UpdateFrom(Device source)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? _)
	{
	}

	private static TimeZoneInfo? TryParseTimezone(JsonElement json)
	{
		return null;
	}

	public static Device FromJson(JsonElement json)
	{
		return null;
	}
}
