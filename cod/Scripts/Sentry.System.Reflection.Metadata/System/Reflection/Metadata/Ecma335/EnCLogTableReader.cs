using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct EnCLogTableReader
	{
		internal readonly int NumberOfRows;

		private readonly int _TokenOffset;

		private readonly int _FuncCodeOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal EnCLogTableReader(int numberOfRows, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset, System.Reflection.Metadata.Ecma335.MetadataStreamKind metadataStreamKind)
		{
			NumberOfRows = 0;
			_TokenOffset = 0;
			_FuncCodeOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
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
}
