using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct NestedClassTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsTypeDefTableRowRefSizeSmall;

		private readonly int _NestedClassOffset;

		private readonly int _EnclosingClassOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal NestedClassTableReader(int numberOfRows, bool declaredSorted, int typeDefTableRowRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsTypeDefTableRowRefSizeSmall = false;
			_NestedClassOffset = 0;
			_EnclosingClassOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal TypeDefinitionHandle GetNestedClass(int rowId)
		{
			return default(TypeDefinitionHandle);
		}

		internal TypeDefinitionHandle GetEnclosingClass(int rowId)
		{
			return default(TypeDefinitionHandle);
		}

		internal TypeDefinitionHandle FindEnclosingType(TypeDefinitionHandle nestedTypeDef)
		{
			return default(TypeDefinitionHandle);
		}

		private bool CheckSorted()
		{
			return false;
		}
	}
}
