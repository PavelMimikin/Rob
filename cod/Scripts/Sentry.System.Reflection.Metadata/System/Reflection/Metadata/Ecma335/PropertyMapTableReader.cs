using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct PropertyMapTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsTypeDefTableRowRefSizeSmall;

		private readonly bool _IsPropertyRefSizeSmall;

		private readonly int _ParentOffset;

		private readonly int _PropertyListOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal PropertyMapTableReader(int numberOfRows, int typeDefTableRowRefSize, int propertyRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsTypeDefTableRowRefSizeSmall = false;
			_IsPropertyRefSizeSmall = false;
			_ParentOffset = 0;
			_PropertyListOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal int FindPropertyMapRowIdFor(TypeDefinitionHandle typeDef)
		{
			return 0;
		}

		internal TypeDefinitionHandle GetParentType(int rowId)
		{
			return default(TypeDefinitionHandle);
		}

		internal int GetPropertyListStartFor(int rowId)
		{
			return 0;
		}
	}
}
