using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct ModuleRefTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsStringHeapRefSizeSmall;

		private readonly int _NameOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal ModuleRefTableReader(int numberOfRows, int stringHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsStringHeapRefSizeSmall = false;
			_NameOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal StringHandle GetName(ModuleReferenceHandle handle)
		{
			return default(StringHandle);
		}
	}
}
