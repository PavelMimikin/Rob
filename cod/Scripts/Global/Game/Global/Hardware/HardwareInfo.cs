using System.Runtime.CompilerServices;

namespace Game.Global.Hardware
{
	public class HardwareInfo
	{
		private const string _unknownValue = "unknown";

		[CompilerGenerated]
		private readonly bool _003CHasAvx2_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CProcessorVendor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CProcessorName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CProcessorIdentifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly uint _003CMicrocodeRevision_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CProcessorCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSystemMemoryMb_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CGraphicsVendorId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CGraphicsMemoryMb_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CGraphicsShaderLevel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CSupportsComputeShaders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003COperatingSystemMajorVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CBiosVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CBiosReleaseDate_003Ek__BackingField;

		public bool HasAvx2
		{
			[CompilerGenerated]
			get
			{
				return _003CHasAvx2_003Ek__BackingField;
			}
		}

		public string ProcessorVendor
		{
			[CompilerGenerated]
			get
			{
				return _003CProcessorVendor_003Ek__BackingField;
			}
		}

		public string ProcessorName
		{
			[CompilerGenerated]
			get
			{
				return _003CProcessorName_003Ek__BackingField;
			}
		}

		public string ProcessorIdentifier
		{
			[CompilerGenerated]
			get
			{
				return _003CProcessorIdentifier_003Ek__BackingField;
			}
		}

		public uint MicrocodeRevision
		{
			[CompilerGenerated]
			get
			{
				return _003CMicrocodeRevision_003Ek__BackingField;
			}
		}

		public int ProcessorCount
		{
			[CompilerGenerated]
			get
			{
				return _003CProcessorCount_003Ek__BackingField;
			}
		}

		public int SystemMemoryMb
		{
			[CompilerGenerated]
			get
			{
				return _003CSystemMemoryMb_003Ek__BackingField;
			}
		}

		public int GraphicsVendorId
		{
			[CompilerGenerated]
			get
			{
				return _003CGraphicsVendorId_003Ek__BackingField;
			}
		}

		public int GraphicsMemoryMb
		{
			[CompilerGenerated]
			get
			{
				return _003CGraphicsMemoryMb_003Ek__BackingField;
			}
		}

		public int GraphicsShaderLevel
		{
			[CompilerGenerated]
			get
			{
				return _003CGraphicsShaderLevel_003Ek__BackingField;
			}
		}

		public bool SupportsComputeShaders
		{
			[CompilerGenerated]
			get
			{
				return _003CSupportsComputeShaders_003Ek__BackingField;
			}
		}

		public int OperatingSystemMajorVersion
		{
			[CompilerGenerated]
			get
			{
				return _003COperatingSystemMajorVersion_003Ek__BackingField;
			}
		}

		public string BiosVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CBiosVersion_003Ek__BackingField;
			}
		}

		public string BiosReleaseDate
		{
			[CompilerGenerated]
			get
			{
				return _003CBiosReleaseDate_003Ek__BackingField;
			}
		}

		public HardwareInfo(bool hasAvx2, string processorVendor, string processorName, string processorIdentifier, uint microcodeRevision, int processorCount, int systemMemoryMb, int graphicsVendorId, int graphicsMemoryMb, int graphicsShaderLevel, bool supportsComputeShaders, int operatingSystemMajorVersion, string biosVersion, string biosReleaseDate)
		{
		}
	}
}
