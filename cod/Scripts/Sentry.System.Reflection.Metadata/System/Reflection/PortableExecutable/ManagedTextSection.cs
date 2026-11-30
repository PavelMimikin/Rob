using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class ManagedTextSection
	{
		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.Characteristics _003CImageCharacteristics_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Reflection.PortableExecutable.Machine _003CMachine_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CILStreamSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMetadataSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CResourceDataSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CStrongNameSignatureSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDebugDataSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMappedFieldDataSize_003Ek__BackingField;

		public const int ManagedResourcesDataAlignment = 8;

		private const string CorEntryPointDll = "mscoree.dll";

		public const int MappedFieldDataAlignment = 8;

		private const int CorHeaderSize = 72;

		public System.Reflection.PortableExecutable.Characteristics ImageCharacteristics
		{
			[CompilerGenerated]
			get
			{
				return _003CImageCharacteristics_003Ek__BackingField;
			}
		}

		public System.Reflection.PortableExecutable.Machine Machine
		{
			[CompilerGenerated]
			get
			{
				return _003CMachine_003Ek__BackingField;
			}
		}

		public int ILStreamSize
		{
			[CompilerGenerated]
			get
			{
				return _003CILStreamSize_003Ek__BackingField;
			}
		}

		public int MetadataSize
		{
			[CompilerGenerated]
			get
			{
				return _003CMetadataSize_003Ek__BackingField;
			}
		}

		public int ResourceDataSize
		{
			[CompilerGenerated]
			get
			{
				return _003CResourceDataSize_003Ek__BackingField;
			}
		}

		public int StrongNameSignatureSize
		{
			[CompilerGenerated]
			get
			{
				return _003CStrongNameSignatureSize_003Ek__BackingField;
			}
		}

		public int DebugDataSize
		{
			[CompilerGenerated]
			get
			{
				return _003CDebugDataSize_003Ek__BackingField;
			}
		}

		public int MappedFieldDataSize
		{
			[CompilerGenerated]
			get
			{
				return _003CMappedFieldDataSize_003Ek__BackingField;
			}
		}

		internal bool RequiresStartupStub
		{
			get
			{
				return false;
			}
		}

		internal bool Requires64bits
		{
			get
			{
				return false;
			}
		}

		public bool Is32Bit
		{
			get
			{
				return false;
			}
		}

		private string CorEntryPointName
		{
			get
			{
				return null;
			}
		}

		private int SizeOfImportAddressTable
		{
			get
			{
				return 0;
			}
		}

		private int SizeOfImportTable
		{
			get
			{
				return 0;
			}
		}

		private static int SizeOfNameTable
		{
			get
			{
				return 0;
			}
		}

		private int SizeOfRuntimeStartupStub
		{
			get
			{
				return 0;
			}
		}

		public int OffsetToILStream
		{
			get
			{
				return 0;
			}
		}

		public ManagedTextSection(System.Reflection.PortableExecutable.Characteristics imageCharacteristics, System.Reflection.PortableExecutable.Machine machine, int ilStreamSize, int metadataSize, int resourceDataSize, int strongNameSignatureSize, int debugDataSize, int mappedFieldDataSize)
		{
		}

		public int CalculateOffsetToMappedFieldDataStream()
		{
			return 0;
		}

		internal int ComputeOffsetToDebugDirectory()
		{
			return 0;
		}

		private int ComputeOffsetToImportTable()
		{
			return 0;
		}

		private int ComputeOffsetToMetadata()
		{
			return 0;
		}

		public int ComputeSizeOfTextSection()
		{
			return 0;
		}

		public int GetEntryPointAddress(int rva)
		{
			return 0;
		}

		public System.Reflection.PortableExecutable.DirectoryEntry GetImportAddressTableDirectoryEntry(int rva)
		{
			return default(System.Reflection.PortableExecutable.DirectoryEntry);
		}

		public System.Reflection.PortableExecutable.DirectoryEntry GetImportTableDirectoryEntry(int rva)
		{
			return default(System.Reflection.PortableExecutable.DirectoryEntry);
		}

		public System.Reflection.PortableExecutable.DirectoryEntry GetCorHeaderDirectoryEntry(int rva)
		{
			return default(System.Reflection.PortableExecutable.DirectoryEntry);
		}

		public void Serialize(BlobBuilder builder, int relativeVirtualAddess, int entryPointTokenOrRelativeVirtualAddress, System.Reflection.PortableExecutable.CorFlags corFlags, ulong baseAddress, BlobBuilder metadataBuilder, BlobBuilder ilBuilder, [Nullable(2)] BlobBuilder mappedFieldDataBuilderOpt, [Nullable(2)] BlobBuilder resourceBuilderOpt, [Nullable(2)] BlobBuilder debugDataBuilderOpt, out Blob strongNameSignature)
		{
			strongNameSignature = default(Blob);
		}

		private void WriteImportAddressTable(BlobBuilder builder, int importTableRva)
		{
		}

		private void WriteImportTable(BlobBuilder builder, int importTableRva, int importAddressTableRva)
		{
		}

		private static void WriteNameTable(BlobBuilder builder)
		{
		}

		private void WriteCorHeader(BlobBuilder builder, int textSectionRva, int entryPointTokenOrRva, System.Reflection.PortableExecutable.CorFlags corFlags)
		{
		}

		private void WriteRuntimeStartupStub(BlobBuilder sectionBuilder, int importAddressTableRva, ulong baseAddress)
		{
		}
	}
}
