using System;
using System.Runtime.CompilerServices;

namespace Sentry.Unity
{
	[NullableContext(2)]
	[Nullable(0)]
	internal sealed class SentrySystemInfoAdapter : ISentrySystemInfo
	{
		[Nullable(1)]
		public static readonly SentrySystemInfoAdapter Instance;

		public int? MainThreadId
		{
			get
			{
				return null;
			}
		}

		public string OperatingSystem
		{
			get
			{
				return null;
			}
		}

		public int? ProcessorCount
		{
			get
			{
				return null;
			}
		}

		public bool? SupportsVibration
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		public Lazy<string> DeviceType
		{
			get
			{
				return null;
			}
		}

		public string CpuDescription
		{
			get
			{
				return null;
			}
		}

		public string DeviceName
		{
			get
			{
				return null;
			}
		}

		[Nullable(1)]
		public Lazy<string> DeviceUniqueIdentifier
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		[Nullable(1)]
		public Lazy<string> DeviceModel
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		public int? SystemMemorySize
		{
			get
			{
				return null;
			}
		}

		public int? GraphicsDeviceId
		{
			get
			{
				return null;
			}
		}

		public string GraphicsDeviceName
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		public Lazy<string> GraphicsDeviceVendorId
		{
			get
			{
				return null;
			}
		}

		public string GraphicsDeviceVendor
		{
			get
			{
				return null;
			}
		}

		public int? GraphicsMemorySize
		{
			get
			{
				return null;
			}
		}

		public Lazy<bool> GraphicsMultiThreaded
		{
			get
			{
				return null;
			}
		}

		public string NpotSupport
		{
			get
			{
				return null;
			}
		}

		public string GraphicsDeviceVersion
		{
			get
			{
				return null;
			}
		}

		public string GraphicsDeviceType
		{
			get
			{
				return null;
			}
		}

		public int? MaxTextureSize
		{
			get
			{
				return null;
			}
		}

		public bool? SupportsDrawCallInstancing
		{
			get
			{
				return null;
			}
		}

		public bool? SupportsRayTracing
		{
			get
			{
				return null;
			}
		}

		public bool? SupportsComputeShaders
		{
			get
			{
				return null;
			}
		}

		public bool? SupportsGeometryShaders
		{
			get
			{
				return null;
			}
		}

		public int? GraphicsShaderLevel
		{
			get
			{
				return null;
			}
		}

		public bool? GraphicsUVStartsAtTop
		{
			get
			{
				return null;
			}
		}

		[Nullable(1)]
		public Lazy<bool> IsDebugBuild
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		public string EditorVersion
		{
			get
			{
				return null;
			}
		}

		public string InstallMode
		{
			get
			{
				return null;
			}
		}

		[Nullable(1)]
		public Lazy<string> TargetFrameRate
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		[Nullable(1)]
		public Lazy<string> CopyTextureSupport
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		[Nullable(1)]
		public Lazy<string> RenderingThreadingMode
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		public Lazy<DateTimeOffset> StartTime
		{
			get
			{
				return null;
			}
		}

		private SentrySystemInfoAdapter()
		{
		}
	}
}
