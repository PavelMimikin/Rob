using System;

namespace Sentry.Unity;

internal sealed class SentrySystemInfoAdapter : ISentrySystemInfo
{
	public static readonly SentrySystemInfoAdapter Instance;

	public int? MainThreadId => null;

	public string? OperatingSystem => null;

	public int? ProcessorCount => null;

	public bool? SupportsVibration => null;

	public Lazy<string>? DeviceType => null;

	public string? CpuDescription => null;

	public string? DeviceName => null;

	public Lazy<string> DeviceUniqueIdentifier => null;

	public Lazy<string> DeviceModel => null;

	public int? SystemMemorySize => null;

	public int? GraphicsDeviceId => null;

	public string? GraphicsDeviceName => null;

	public Lazy<string>? GraphicsDeviceVendorId => null;

	public string? GraphicsDeviceVendor => null;

	public int? GraphicsMemorySize => null;

	public Lazy<bool>? GraphicsMultiThreaded => null;

	public string? NpotSupport => null;

	public string? GraphicsDeviceVersion => null;

	public string? GraphicsDeviceType => null;

	public int? MaxTextureSize => null;

	public bool? SupportsDrawCallInstancing => null;

	public bool? SupportsRayTracing => null;

	public bool? SupportsComputeShaders => null;

	public bool? SupportsGeometryShaders => null;

	public int? GraphicsShaderLevel => null;

	public bool? GraphicsUVStartsAtTop => null;

	public Lazy<bool> IsDebugBuild => null;

	public string? EditorVersion => null;

	public string? InstallMode => null;

	public Lazy<string> TargetFrameRate => null;

	public Lazy<string> CopyTextureSupport => null;

	public Lazy<string> RenderingThreadingMode => null;

	public Lazy<DateTimeOffset>? StartTime => null;

	private SentrySystemInfoAdapter()
	{
	}
}
