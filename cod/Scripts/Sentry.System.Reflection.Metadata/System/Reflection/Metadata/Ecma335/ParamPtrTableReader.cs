using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct ParamPtrTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsParamTableRowRefSizeSmall;

		private readonly int _ParamOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal ParamPtrTableReader(int numberOfRows, int paramTableRowRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsParamTableRowRefSizeSmall = false;
			_ParamOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal ParameterHandle GetParamFor(int rowId)
		{
			return default(ParameterHandle);
		}
	}
}
