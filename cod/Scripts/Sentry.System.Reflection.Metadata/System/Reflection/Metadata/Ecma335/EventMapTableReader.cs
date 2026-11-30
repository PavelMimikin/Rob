using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct EventMapTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsTypeDefTableRowRefSizeSmall;

		private readonly bool _IsEventRefSizeSmall;

		private readonly int _ParentOffset;

		private readonly int _EventListOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal EventMapTableReader(int numberOfRows, int typeDefTableRowRefSize, int eventRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsTypeDefTableRowRefSizeSmall = false;
			_IsEventRefSizeSmall = false;
			_ParentOffset = 0;
			_EventListOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal int FindEventMapRowIdFor(TypeDefinitionHandle typeDef)
		{
			return 0;
		}

		internal TypeDefinitionHandle GetParentType(int rowId)
		{
			return default(TypeDefinitionHandle);
		}

		internal int GetEventListStartFor(int rowId)
		{
			return 0;
		}
	}
}
