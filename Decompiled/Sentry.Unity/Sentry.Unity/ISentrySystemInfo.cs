using System;

namespace Sentry.Unity;

internal interface ISentrySystemInfo
{
	int? MainThreadId { get; }

	string? OperatingSystem { get; }

	int? ProcessorCount { get; }

	bool? SupportsVibration { get; }

	Lazy<string>? DeviceType { get; }

	string? CpuDescription { get; }

	string? DeviceName { get; }

	Lazy<string>? DeviceUniqueIdentifier { get; }

	Lazy<string>? DeviceModel { get; }

	int? SystemMemorySize { get; }

	int? GraphicsDeviceId { get; }

	string? GraphicsDeviceName { get; }

	Lazy<string>? GraphicsDeviceVendorId { get; }

	string? GraphicsDeviceVendor { get; }

	int? GraphicsMemorySize { get; }

	Lazy<bool>? GraphicsMultiThreaded { get; }

	string? NpotSupport { get; }

	string? GraphicsDeviceVersion { get; }

	string? GraphicsDeviceType { get; }

	int? MaxTextureSize { get; }

	bool? SupportsDrawCallInstancing { get; }

	bool? SupportsRayTracing { get; }

	bool? SupportsComputeShaders { get; }

	bool? SupportsGeometryShaders { get; }

	int? GraphicsShaderLevel { get; }

	bool? GraphicsUVStartsAtTop { get; }

	Lazy<bool>? IsDebugBuild { get; }

	string? EditorVersion { get; }

	string? InstallMode { get; }

	Lazy<string>? TargetFrameRate { get; }

	Lazy<string>? CopyTextureSupport { get; }

	Lazy<string>? RenderingThreadingMode { get; }

	Lazy<DateTimeOffset>? StartTime { get; }
}
