using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct LocalVariableTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _isStringHeapRefSizeSmall;

		private readonly int _attributesOffset;

		private readonly int _indexOffset;

		private readonly int _nameOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal LocalVariableTableReader(int numberOfRows, int stringHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_isStringHeapRefSizeSmall = false;
			_attributesOffset = 0;
			_indexOffset = 0;
			_nameOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal LocalVariableAttributes GetAttributes(LocalVariableHandle handle)
		{
			return LocalVariableAttributes.None;
		}

		internal ushort GetIndex(LocalVariableHandle handle)
		{
			return 0;
		}

		internal StringHandle GetName(LocalVariableHandle handle)
		{
			return default(StringHandle);
		}
	}
}
