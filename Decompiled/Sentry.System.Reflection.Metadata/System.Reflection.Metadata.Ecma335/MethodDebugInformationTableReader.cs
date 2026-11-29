using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct MethodDebugInformationTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _isDocumentRefSmall = false;

	private readonly bool _isBlobHeapRefSizeSmall = false;

	private const int DocumentOffset = 0;

	private readonly int _sequencePointsOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal MethodDebugInformationTableReader(int numberOfRows, int documentRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal DocumentHandle GetDocument(MethodDebugInformationHandle handle)
	{
		return default;
	}

	internal BlobHandle GetSequencePoints(MethodDebugInformationHandle handle)
	{
		return default;
	}
}
