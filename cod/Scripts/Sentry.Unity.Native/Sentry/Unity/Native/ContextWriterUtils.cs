using System.Runtime.CompilerServices;

namespace Sentry.Unity.Native
{
	[NullableContext(2)]
	[Nullable(0)]
	internal static class ContextWriterUtils
	{
		internal static void WriteApp(string AppStartTime, string AppBuildType)
		{
		}

		internal static void WriteOS(string OperatingSystemRawDescription)
		{
		}

		internal static void WriteDevice(int? DeviceProcessorCount, string DeviceCpuDescription, string DeviceTimezone, bool? DeviceSupportsVibration, string DeviceName, bool? DeviceSimulator, string DeviceDeviceUniqueIdentifier, string DeviceDeviceType, string DeviceModel, long? DeviceMemorySize)
		{
		}

		internal static void WriteGpu(int? GpuId, string GpuName, string GpuVendorName, int? GpuMemorySize, string GpuNpotSupport, string GpuVersion, string GpuApiType, int? GpuMaxTextureSize, bool? GpuSupportsDrawCallInstancing, bool? GpuSupportsRayTracing, bool? GpuSupportsComputeShaders, bool? GpuSupportsGeometryShaders, string GpuVendorId, bool? GpuMultiThreadedRendering, string GpuGraphicsShaderLevel)
		{
		}

		internal static void WriteUnity(string EditorVersion, string UnityInstallMode, string UnityTargetFrameRate, string UnityCopyTextureSupport, string UnityRenderingThreadingMode)
		{
		}
	}
}
