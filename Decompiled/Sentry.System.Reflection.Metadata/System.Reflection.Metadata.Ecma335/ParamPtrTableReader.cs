using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct ParamPtrTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsParamTableRowRefSizeSmall = false;

	private readonly int _ParamOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal ParamPtrTableReader(int numberOfRows, int paramTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal ParameterHandle GetParamFor(int rowId)
	{
		return default;
	}
}
