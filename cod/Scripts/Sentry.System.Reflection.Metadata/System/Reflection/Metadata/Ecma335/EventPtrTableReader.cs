using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct EventPtrTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsEventTableRowRefSizeSmall;

		private readonly int _EventOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal EventPtrTableReader(int numberOfRows, int eventTableRowRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsEventTableRowRefSizeSmall = false;
			_EventOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal EventDefinitionHandle GetEventFor(int rowId)
		{
			return default(EventDefinitionHandle);
		}
	}
}
