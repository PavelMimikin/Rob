using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct EnCLogTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly int _TokenOffset = 0;

	private readonly int _FuncCodeOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal EnCLogTableReader(int numberOfRows, MemoryBlock containingBlock, int containingBlockOffset, MetadataStreamKind metadataStreamKind)
	{
	}

	internal uint GetToken(int rowId)
	{
		return 0u;
	}

	internal EditAndContinueOperation GetFuncCode(int rowId)
	{
		return EditAndContinueOperation.Default;
	}
}
