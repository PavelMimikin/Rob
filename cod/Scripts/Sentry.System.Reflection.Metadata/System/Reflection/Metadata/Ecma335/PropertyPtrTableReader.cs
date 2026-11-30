using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct PropertyPtrTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsPropertyTableRowRefSizeSmall;

		private readonly int _PropertyOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal PropertyPtrTableReader(int numberOfRows, int propertyTableRowRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsPropertyTableRowRefSizeSmall = false;
			_PropertyOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal PropertyDefinitionHandle GetPropertyFor(int rowId)
		{
			return default(PropertyDefinitionHandle);
		}
	}
}
