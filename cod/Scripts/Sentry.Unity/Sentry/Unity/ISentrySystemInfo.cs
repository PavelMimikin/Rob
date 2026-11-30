using System;
using System.Runtime.CompilerServices;

namespace Sentry.Unity
{
	[NullableContext(2)]
	internal interface ISentrySystemInfo
	{
		int? MainThreadId { get; }

		string OperatingSystem { get; }

		int? ProcessorCount { get; }

		bool? SupportsVibration { get; }

		[Nullable(new byte[] { 2, 1 })]
		Lazy<string> DeviceType { get; }

		string CpuDescription { get; }

		string DeviceName { get; }

		[Nullable(new byte[] { 2, 1 })]
		Lazy<string> DeviceUniqueIdentifier { get; }

		[Nullable(new byte[] { 2, 1 })]
		Lazy<string> DeviceModel { get; }

		int? SystemMemorySize { get; }

		int? GraphicsDeviceId { get; }

		string GraphicsDeviceName { get; }

		[Nullable(new byte[] { 2, 1 })]
		Lazy<string> GraphicsDeviceVendorId { get; }

		string GraphicsDeviceVendor { get; }

		int? GraphicsMemorySize { get; }

		Lazy<bool> GraphicsMultiThreaded { get; }

		string NpotSupport { get; }

		string GraphicsDeviceVersion { get; }

		string GraphicsDeviceType { get; }

		int? MaxTextureSize { get; }

		bool? SupportsDrawCallInstancing { get; }

		bool? SupportsRayTracing { get; }

		bool? SupportsComputeShaders { get; }

		bool? SupportsGeometryShaders { get; }

		int? GraphicsShaderLevel { get; }

		bool? GraphicsUVStartsAtTop { get; }

		Lazy<bool> IsDebugBuild { get; }

		string EditorVersion { get; }

		string InstallMode { get; }

		[Nullable(new byte[] { 2, 1 })]
		Lazy<string> TargetFrameRate { get; }

		[Nullable(new byte[] { 2, 1 })]
		Lazy<string> CopyTextureSupport { get; }

		[Nullable(new byte[] { 2, 1 })]
		Lazy<string> RenderingThreadingMode { get; }

		Lazy<DateTimeOffset> StartTime { get; }
	}
}
