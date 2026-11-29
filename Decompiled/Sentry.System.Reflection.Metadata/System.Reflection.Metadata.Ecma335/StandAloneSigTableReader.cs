using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct StandAloneSigTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsBlobHeapRefSizeSmall = false;

	private readonly int _SignatureOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal StandAloneSigTableReader(int numberOfRows, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal BlobHandle GetSignature(int rowId)
	{
		return default;
	}
}
