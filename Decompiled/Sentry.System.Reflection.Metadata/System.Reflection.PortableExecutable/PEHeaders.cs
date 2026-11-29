using System.Collections.Immutable;
using System.IO;

namespace System.Reflection.PortableExecutable;

internal sealed class PEHeaders
{
	private readonly CoffHeader _coffHeader;

	private readonly PEHeader _peHeader;

	private readonly ImmutableArray<SectionHeader> _sectionHeaders;

	private readonly CorHeader _corHeader;

	private readonly bool _isLoadedImage;

	private readonly int _metadataStartOffset;

	private readonly int _metadataSize;

	private readonly int _coffHeaderStartOffset;

	private readonly int _corHeaderStartOffset;

	private readonly int _peHeaderStartOffset;

	internal const ushort DosSignature = 23117;

	internal const int PESignatureOffsetLocation = 60;

	internal const uint PESignature = 17744u;

	internal const int PESignatureSize = 4;

	public int MetadataStartOffset => 0;

	public int MetadataSize => 0;

	public CoffHeader CoffHeader => null;

	public int CoffHeaderStartOffset => 0;

	public bool IsCoffOnly => false;

	public PEHeader? PEHeader => null;

	public int PEHeaderStartOffset => 0;

	public ImmutableArray<SectionHeader> SectionHeaders => default;

	public CorHeader? CorHeader => null;

	public int CorHeaderStartOffset => 0;

	public bool IsConsoleApplication => false;

	public bool IsDll => false;

	public bool IsExe => false;

	public PEHeaders(Stream peStream)
	{
	}

	public PEHeaders(Stream peStream, int size)
	{
	}

	public PEHeaders(Stream peStream, int size, bool isLoadedImage)
	{
	}

	private bool TryCalculateCorHeaderOffset(long peStreamSize, out int startOffset)
	{
		startOffset = default;
		return false;
	}

	private void SkipDosHeader(ref PEBinaryReader reader, out bool isCOFFOnly)
	{
		isCOFFOnly = default;
	}

	private ImmutableArray<SectionHeader> ReadSectionHeaders(ref PEBinaryReader reader)
	{
		return default;
	}

	public bool TryGetDirectoryOffset(DirectoryEntry directory, out int offset)
	{
		offset = default;
		return false;
	}

	internal bool TryGetDirectoryOffset(DirectoryEntry directory, out int offset, bool canCrossSectionBoundary)
	{
		offset = default;
		return false;
	}

	public int GetContainingSectionIndex(int relativeVirtualAddress)
	{
		return 0;
	}

	internal int IndexOfSection(string name)
	{
		return 0;
	}

	private void CalculateMetadataLocation(long peImageSize, out int start, out int size)
	{
		start = default;
		size = default;
	}
}
