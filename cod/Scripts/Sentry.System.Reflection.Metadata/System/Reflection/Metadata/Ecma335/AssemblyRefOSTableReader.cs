using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct AssemblyRefOSTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsAssemblyRefTableRowRefSizeSmall;

		private readonly int _OSPlatformIdOffset;

		private readonly int _OSMajorVersionIdOffset;

		private readonly int _OSMinorVersionIdOffset;

		private readonly int _AssemblyRefOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal AssemblyRefOSTableReader(int numberOfRows, int assemblyRefTableRowRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsAssemblyRefTableRowRefSizeSmall = false;
			_OSPlatformIdOffset = 0;
			_OSMajorVersionIdOffset = 0;
			_OSMinorVersionIdOffset = 0;
			_AssemblyRefOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}
	}
}
