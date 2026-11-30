using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct StateMachineMethodTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _isMethodRefSizeSmall;

		private const int MoveNextMethodOffset = 0;

		private readonly int _kickoffMethodOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal StateMachineMethodTableReader(int numberOfRows, bool declaredSorted, int methodRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_isMethodRefSizeSmall = false;
			_kickoffMethodOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal System.Reflection.Metadata.MethodDefinitionHandle FindKickoffMethod(int moveNextMethodRowId)
		{
			return default(System.Reflection.Metadata.MethodDefinitionHandle);
		}

		private System.Reflection.Metadata.MethodDefinitionHandle GetKickoffMethod(int rowId)
		{
			return default(System.Reflection.Metadata.MethodDefinitionHandle);
		}
	}
}
