using System.Collections.Immutable;
using System.IO;
using System.Reflection.Internal;
using System.Reflection.Metadata;

namespace System.Reflection.PortableExecutable;

internal sealed class PEReader : IDisposable
{
	private MemoryBlockProvider _peImage;

	private PEHeaders _lazyPEHeaders;

	private AbstractMemoryBlock _lazyMetadataBlock;

	private AbstractMemoryBlock _lazyImageBlock;

	private AbstractMemoryBlock[] _lazyPESectionBlocks;

	public bool IsLoadedImage { get; }

	public PEHeaders PEHeaders => null;

	public bool IsEntireImageAvailable => false;

	public bool HasMetadata => false;

	public unsafe PEReader(byte* peImage, int size)
	{
	}

	public unsafe PEReader(byte* peImage, int size, bool isLoadedImage)
	{
	}

	public PEReader(Stream peStream)
	{
	}

	public PEReader(Stream peStream, PEStreamOptions options)
	{
	}

	public PEReader(Stream peStream, PEStreamOptions options, int size)
	{
	}

	public PEReader(ImmutableArray<byte> peImage)
	{
	}

	public void Dispose()
	{
	}

	private MemoryBlockProvider GetPEImage()
	{
		return null;
	}

	private void InitializePEHeaders()
	{
	}

	private static PEHeaders ReadPEHeadersNoLock(Stream stream, long imageStartPosition, int imageSize, bool isLoadedImage)
	{
		return null;
	}

	private AbstractMemoryBlock GetEntireImageBlock()
	{
		return null;
	}

	private AbstractMemoryBlock GetMetadataBlock()
	{
		return null;
	}

	private AbstractMemoryBlock GetPESectionBlock(int index)
	{
		return null;
	}

	public PEMemoryBlock GetEntireImage()
	{
		return default;
	}

	public PEMemoryBlock GetMetadata()
	{
		return default;
	}

	public PEMemoryBlock GetSectionData(int relativeVirtualAddress)
	{
		return default;
	}

	public PEMemoryBlock GetSectionData(string sectionName)
	{
		return default;
	}

	public ImmutableArray<DebugDirectoryEntry> ReadDebugDirectory()
	{
		return default;
	}

	internal static ImmutableArray<DebugDirectoryEntry> ReadDebugDirectoryEntries(BlobReader reader)
	{
		return default;
	}

	private AbstractMemoryBlock GetDebugDirectoryEntryDataBlock(DebugDirectoryEntry entry)
	{
		return null;
	}

	public CodeViewDebugDirectoryData ReadCodeViewDebugDirectoryData(DebugDirectoryEntry entry)
	{
		return default;
	}

	internal static CodeViewDebugDirectoryData DecodeCodeViewDebugDirectoryData(AbstractMemoryBlock block)
	{
		return default;
	}

	public PdbChecksumDebugDirectoryData ReadPdbChecksumDebugDirectoryData(DebugDirectoryEntry entry)
	{
		return default;
	}

	internal static PdbChecksumDebugDirectoryData DecodePdbChecksumDebugDirectoryData(AbstractMemoryBlock block)
	{
		return default;
	}

	public bool TryOpenAssociatedPortablePdb(string peImagePath, Func<string, Stream?> pdbFileStreamProvider, out MetadataReaderProvider? pdbReaderProvider, out string? pdbPath)
	{
		pdbReaderProvider = null;
		pdbPath = null;
		return false;
	}

	private bool TryOpenCodeViewPortablePdb(DebugDirectoryEntry codeViewEntry, string peImageDirectory, Func<string, Stream> pdbFileStreamProvider, out MetadataReaderProvider provider, out string pdbPath, ref Exception errorToReport)
	{
		provider = null;
		pdbPath = null;
		return false;
	}

	private bool TryOpenPortablePdbFile(string path, BlobContentId id, Func<string, Stream> pdbFileStreamProvider, out MetadataReaderProvider provider, ref Exception errorToReport)
	{
		provider = null;
		return false;
	}

	private void TryOpenEmbeddedPortablePdb(DebugDirectoryEntry embeddedPdbEntry, ref bool openedEmbeddedPdb, ref MetadataReaderProvider provider, ref Exception errorToReport)
	{
	}

	public MetadataReaderProvider ReadEmbeddedPortablePdbDebugDirectoryData(DebugDirectoryEntry entry)
	{
		return null;
	}

	internal static void ValidateEmbeddedPortablePdbVersion(DebugDirectoryEntry entry)
	{
	}

	internal static ImmutableArray<byte> DecodeEmbeddedPortablePdbDebugDirectoryData(AbstractMemoryBlock block)
	{
		return default;
	}
}
