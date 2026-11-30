using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	internal sealed class PEHeader
	{
		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.PEMagic _003CMagic_003Ek__BackingField;

		[CompilerGenerated]
		private readonly byte _003CMajorLinkerVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly byte _003CMinorLinkerVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSizeOfCode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSizeOfInitializedData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSizeOfUninitializedData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CAddressOfEntryPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBaseOfCode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBaseOfData_003Ek__BackingField;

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
		private readonly int _003CSizeOfImage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSizeOfHeaders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly uint _003CCheckSum_003Ek__BackingField;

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

		[CompilerGenerated]
		private readonly int _003CNumberOfRvaAndSizes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CExportTableDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CImportTableDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CResourceTableDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CExceptionTableDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CCertificateTableDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CBaseRelocationTableDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CDebugTableDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CCopyrightTableDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CGlobalPointerTableDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CThreadLocalStorageTableDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CLoadConfigTableDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CBoundImportTableDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CImportAddressTableDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CDelayImportTableDirectory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.DirectoryEntry _003CCorHeaderTableDirectory_003Ek__BackingField;

		internal const int OffsetOfChecksum = 64;

		public System.Reflection.PortableExecutable.PEMagic Magic
		{
			[CompilerGenerated]
			get
			{
				return _003CMagic_003Ek__BackingField;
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

		public int SizeOfCode
		{
			[CompilerGenerated]
			get
			{
				return _003CSizeOfCode_003Ek__BackingField;
			}
		}

		public int SizeOfInitializedData
		{
			[CompilerGenerated]
			get
			{
				return _003CSizeOfInitializedData_003Ek__BackingField;
			}
		}

		public int SizeOfUninitializedData
		{
			[CompilerGenerated]
			get
			{
				return _003CSizeOfUninitializedData_003Ek__BackingField;
			}
		}

		public int AddressOfEntryPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CAddressOfEntryPoint_003Ek__BackingField;
			}
		}

		public int BaseOfCode
		{
			[CompilerGenerated]
			get
			{
				return _003CBaseOfCode_003Ek__BackingField;
			}
		}

		public int BaseOfData
		{
			[CompilerGenerated]
			get
			{
				return _003CBaseOfData_003Ek__BackingField;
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

		public int SizeOfImage
		{
			[CompilerGenerated]
			get
			{
				return _003CSizeOfImage_003Ek__BackingField;
			}
		}

		public int SizeOfHeaders
		{
			[CompilerGenerated]
			get
			{
				return _003CSizeOfHeaders_003Ek__BackingField;
			}
		}

		public uint CheckSum
		{
			[CompilerGenerated]
			get
			{
				return _003CCheckSum_003Ek__BackingField;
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

		public int NumberOfRvaAndSizes
		{
			[CompilerGenerated]
			get
			{
				return _003CNumberOfRvaAndSizes_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry ExportTableDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CExportTableDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry ImportTableDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CImportTableDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry ResourceTableDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CResourceTableDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry ExceptionTableDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CExceptionTableDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry CertificateTableDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CCertificateTableDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry BaseRelocationTableDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CBaseRelocationTableDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry DebugTableDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CDebugTableDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry CopyrightTableDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CCopyrightTableDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry GlobalPointerTableDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CGlobalPointerTableDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry ThreadLocalStorageTableDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CThreadLocalStorageTableDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry LoadConfigTableDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CLoadConfigTableDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry BoundImportTableDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CBoundImportTableDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry ImportAddressTableDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CImportAddressTableDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry DelayImportTableDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CDelayImportTableDirectory_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.DirectoryEntry CorHeaderTableDirectory
		{
			[CompilerGenerated]
			get
			{
				return _003CCorHeaderTableDirectory_003Ek__BackingField;
			}
		}

		internal static int Size(bool is32Bit)
		{
			return 0;
		}

		internal PEHeader(ref System.Reflection.PortableExecutable.PEBinaryReader reader)
		{
		}
	}
}
