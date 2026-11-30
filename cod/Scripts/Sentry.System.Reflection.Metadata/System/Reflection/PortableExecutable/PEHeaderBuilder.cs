using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class PEHeaderBuilder
	{
		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.Machine _003CMachine_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.Characteristics _003CImageCharacteristics_003Ek__BackingField;

		[CompilerGenerated]
		private readonly byte _003CMajorLinkerVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly byte _003CMinorLinkerVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ulong _003CImageBase_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSectionAlignment_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CFileAlignment_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ushort _003CMajorOperatingSystemVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ushort _003CMinorOperatingSystemVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ushort _003CMajorImageVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ushort _003CMinorImageVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ushort _003CMajorSubsystemVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ushort _003CMinorSubsystemVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.Subsystem _003CSubsystem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DllCharacteristics _003CDllCharacteristics_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ulong _003CSizeOfStackReserve_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ulong _003CSizeOfStackCommit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ulong _003CSizeOfHeapReserve_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ulong _003CSizeOfHeapCommit_003Ek__BackingField;

		public System.Reflection.PortableExecutable.Machine Machine
		{
			[CompilerGenerated]
			get
			{
				return _003CMachine_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.Characteristics ImageCharacteristics
		{
			[CompilerGenerated]
			get
			{
				return _003CImageCharacteristics_003Ek__BackingField;
			}
		}

		public byte MajorLinkerVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CMajorLinkerVersion_003Ek__BackingField;
			}
		}

		public byte MinorLinkerVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CMinorLinkerVersion_003Ek__BackingField;
			}
		}

		public ulong ImageBase
		{
			[CompilerGenerated]
			get
			{
				return _003CImageBase_003Ek__BackingField;
			}
		}

		public int SectionAlignment
		{
			[CompilerGenerated]
			get
			{
				return _003CSectionAlignment_003Ek__BackingField;
			}
		}

		public int FileAlignment
		{
			[CompilerGenerated]
			get
			{
				return _003CFileAlignment_003Ek__BackingField;
			}
		}

		public ushort MajorOperatingSystemVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CMajorOperatingSystemVersion_003Ek__BackingField;
			}
		}

		public ushort MinorOperatingSystemVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CMinorOperatingSystemVersion_003Ek__BackingField;
			}
		}

		public ushort MajorImageVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CMajorImageVersion_003Ek__BackingField;
			}
		}

		public ushort MinorImageVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CMinorImageVersion_003Ek__BackingField;
			}
		}

		public ushort MajorSubsystemVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CMajorSubsystemVersion_003Ek__BackingField;
			}
		}

		public ushort MinorSubsystemVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CMinorSubsystemVersion_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.Subsystem Subsystem
		{
			[CompilerGenerated]
			get
			{
				return _003CSubsystem_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DllCharacteristics DllCharacteristics
		{
			[CompilerGenerated]
			get
			{
				return _003CDllCharacteristics_003Ek__BackingField;
			}
		}

		public ulong SizeOfStackReserve
		{
			[CompilerGenerated]
			get
			{
				return _003CSizeOfStackReserve_003Ek__BackingField;
			}
		}

		public ulong SizeOfStackCommit
		{
			[CompilerGenerated]
			get
			{
				return _003CSizeOfStackCommit_003Ek__BackingField;
			}
		}

		public ulong SizeOfHeapReserve
		{
			[CompilerGenerated]
			get
			{
				return _003CSizeOfHeapReserve_003Ek__BackingField;
			}
		}

		public ulong SizeOfHeapCommit
		{
			[CompilerGenerated]
			get
			{
				return _003CSizeOfHeapCommit_003Ek__BackingField;
			}
		}

		internal bool Is32Bit
		{
			get
			{
				return false;
			}
		}

		public PEHeaderBuilder(System.Reflection.PortableExecutable.Machine machine = System.Reflection.PortableExecutable.Machine.Unknown, int sectionAlignment = 8192, int fileAlignment = 512, ulong imageBase = 4194304uL, byte majorLinkerVersion = 48, byte minorLinkerVersion = 0, ushort majorOperatingSystemVersion = 4, ushort minorOperatingSystemVersion = 0, ushort majorImageVersion = 0, ushort minorImageVersion = 0, ushort majorSubsystemVersion = 4, ushort minorSubsystemVersion = 0, System.Reflection.PortableExecutable.Subsystem subsystem = System.Reflection.PortableExecutable.Subsystem.WindowsCui, System.Reflection.PortableExecutable.DllCharacteristics dllCharacteristics = System.Reflection.PortableExecutable.DllCharacteristics.DynamicBase | System.Reflection.PortableExecutable.DllCharacteristics.NxCompatible | System.Reflection.PortableExecutable.DllCharacteristics.NoSeh | System.Reflection.PortableExecutable.DllCharacteristics.TerminalServerAware, System.Reflection.PortableExecutable.Characteristics imageCharacteristics = System.Reflection.PortableExecutable.Characteristics.Dll, ulong sizeOfStackReserve = 1048576uL, ulong sizeOfStackCommit = 4096uL, ulong sizeOfHeapReserve = 1048576uL, ulong sizeOfHeapCommit = 4096uL)
		{
		}

		public static PEHeaderBuilder CreateExecutableHeader()
		{
			return null;
		}

		public static PEHeaderBuilder CreateLibraryHeader()
		{
			return null;
		}

		internal int ComputeSizeOfPEHeaders(int sectionCount)
		{
			return 0;
		}
	}
}
