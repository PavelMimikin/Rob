using System.Reflection.Metadata;

namespace System.Reflection.PortableExecutable;

internal sealed class ManagedTextSection
{
	public const int ManagedResourcesDataAlignment = 8;

	private const string CorEntryPointDll = "mscoree.dll";

	public const int MappedFieldDataAlignment = 8;

	private const int CorHeaderSize = 72;

	public Characteristics ImageCharacteristics { get; }

	public Machine Machine { get; }

	public int ILStreamSize { get; }

	public int MetadataSize { get; }

	public int ResourceDataSize { get; }

	public int StrongNameSignatureSize { get; }

	public int DebugDataSize { get; }

	public int MappedFieldDataSize { get; }

	internal bool RequiresStartupStub => false;

	internal bool Requires64bits => false;

	public bool Is32Bit => false;

	private string CorEntryPointName => null;

	private int SizeOfImportAddressTable => 0;

	private int SizeOfImportTable => 0;

	private static int SizeOfNameTable => 0;

	private int SizeOfRuntimeStartupStub => 0;

	public int OffsetToILStream => 0;

	public ManagedTextSection(Characteristics imageCharacteristics, Machine machine, int ilStreamSize, int metadataSize, int resourceDataSize, int strongNameSignatureSize, int debugDataSize, int mappedFieldDataSize)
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

	public DirectoryEntry GetImportAddressTableDirectoryEntry(int rva)
	{
		return default;
	}

	public DirectoryEntry GetImportTableDirectoryEntry(int rva)
	{
		return default;
	}

	public DirectoryEntry GetCorHeaderDirectoryEntry(int rva)
	{
		return default;
	}

	public void Serialize(BlobBuilder builder, int relativeVirtualAddess, int entryPointTokenOrRelativeVirtualAddress, CorFlags corFlags, ulong baseAddress, BlobBuilder metadataBuilder, BlobBuilder ilBuilder, BlobBuilder? mappedFieldDataBuilderOpt, BlobBuilder? resourceBuilderOpt, BlobBuilder? debugDataBuilderOpt, out Blob strongNameSignature)
	{
		strongNameSignature = default;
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

	private void WriteCorHeader(BlobBuilder builder, int textSectionRva, int entryPointTokenOrRva, CorFlags corFlags)
	{
	}

	private void WriteRuntimeStartupStub(BlobBuilder sectionBuilder, int importAddressTableRva, ulong baseAddress)
	{
	}
}
