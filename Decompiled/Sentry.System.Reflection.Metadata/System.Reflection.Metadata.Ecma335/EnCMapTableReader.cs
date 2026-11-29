using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct EnCMapTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly int _TokenOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal EnCMapTableReader(int numberOfRows, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal uint GetToken(int rowId)
	{
		return 0u;
	}
}
