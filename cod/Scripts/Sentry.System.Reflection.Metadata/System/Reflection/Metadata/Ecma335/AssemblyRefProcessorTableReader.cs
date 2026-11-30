using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct AssemblyRefProcessorTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsAssemblyRefTableRowSizeSmall;

		private readonly int _ProcessorOffset;

		private readonly int _AssemblyRefOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal AssemblyRefProcessorTableReader(int numberOfRows, int assemblyRefTableRowRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsAssemblyRefTableRowSizeSmall = false;
			_ProcessorOffset = 0;
			_AssemblyRefOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}
	}
}
