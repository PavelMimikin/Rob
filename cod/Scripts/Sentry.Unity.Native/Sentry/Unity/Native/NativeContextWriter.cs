using System.Runtime.CompilerServices;

namespace Sentry.Unity.Native
{
	internal class NativeContextWriter : ContextWriter
	{
		[NullableContext(2)]
		protected override void WriteScope(string AppStartTime, string AppBuildType, string OperatingSystemRawDescription, int? DeviceProcessorCount, string DeviceCpuDescription, string DeviceTimezone, bool? DeviceSupportsVibration, string DeviceName, bool? DeviceSimulator, string DeviceDeviceUniqueIdentifier, string DeviceDeviceType, string DeviceModel, long? DeviceMemorySize, int? GpuId, string GpuName, string GpuVendorName, int? GpuMemorySize, string GpuNpotSupport, string GpuVersion, string GpuApiType, int? GpuMaxTextureSize, bool? GpuSupportsDrawCallInstancing, bool? GpuSupportsRayTracing, bool? GpuSupportsComputeShaders, bool? GpuSupportsGeometryShaders, string GpuVendorId, bool? GpuMultiThreadedRendering, string GpuGraphicsShaderLevel, string EditorVersion, string UnityInstallMode, string UnityTargetFrameRate, string UnityCopyTextureSupport, string UnityRenderingThreadingMode)
		{
		}
	}
}
