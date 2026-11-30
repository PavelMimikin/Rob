using System;
using System.Runtime.CompilerServices;

namespace Sentry.Unity
{
	[NullableContext(2)]
	[Nullable(0)]
	internal static class MainThreadData
	{
		internal static int? MainThreadId { get; set; }

		public static string OperatingSystem { get; set; }

		public static int? ProcessorCount { get; set; }

		public static bool? SupportsVibration { get; set; }

		public static string DeviceType { get; set; }

		public static string CpuDescription { get; set; }

		public static string DeviceName { get; set; }

		public static string DeviceUniqueIdentifier { get; set; }

		public static string DeviceModel { get; set; }

		public static int? SystemMemorySize { get; set; }

		public static int? GraphicsDeviceId { get; set; }

		public static string GraphicsDeviceName { get; set; }

		public static string GraphicsDeviceVendorId { get; set; }

		public static string GraphicsDeviceVendor { get; set; }

		public static int? GraphicsMemorySize { get; set; }

		public static bool? GraphicsMultiThreaded { get; set; }

		public static string NpotSupport { get; set; }

		public static string GraphicsDeviceVersion { get; set; }

		public static string GraphicsDeviceType { get; set; }

		public static int? MaxTextureSize { get; set; }

		public static bool? SupportsDrawCallInstancing { get; set; }

		public static bool? SupportsRayTracing { get; set; }

		public static bool? SupportsComputeShaders { get; set; }

		public static bool? SupportsGeometryShaders { get; set; }

		public static int? GraphicsShaderLevel { get; set; }

		public static bool? IsDebugBuild { get; set; }

		public static string EditorVersion { get; set; }

		public static string InstallMode { get; set; }

		public static string TargetFrameRate { get; set; }

		public static string CopyTextureSupport { get; set; }

		public static string RenderingThreadingMode { get; set; }

		public static DateTimeOffset? StartTime { get; set; }

		internal static ISentrySystemInfo SentrySystemInfo { get; set; }

		public static bool IsMainThread()
		{
			return false;
		}

		public static void CollectData()
		{
		}
	}
}
