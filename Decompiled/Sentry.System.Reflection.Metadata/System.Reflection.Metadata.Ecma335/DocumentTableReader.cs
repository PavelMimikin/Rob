using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct DocumentTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _isGuidHeapRefSizeSmall = false;

	private readonly bool _isBlobHeapRefSizeSmall = false;

	private const int NameOffset = 0;

	private readonly int _hashAlgorithmOffset = 0;

	private readonly int _hashOffset = 0;

	private readonly int _languageOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal DocumentTableReader(int numberOfRows, int guidHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal DocumentNameBlobHandle GetName(DocumentHandle handle)
	{
		return default;
	}

	internal GuidHandle GetHashAlgorithm(DocumentHandle handle)
	{
		return default;
	}

	internal BlobHandle GetHash(DocumentHandle handle)
	{
		return default;
	}

	internal GuidHandle GetLanguage(DocumentHandle handle)
	{
		return default;
	}
}
