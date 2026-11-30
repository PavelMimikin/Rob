using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct AssemblyOSTableReader
	{
		internal readonly int NumberOfRows;

		private readonly int _OSPlatformIdOffset;

		private readonly int _OSMajorVersionIdOffset;

		private readonly int _OSMinorVersionIdOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal AssemblyOSTableReader(int numberOfRows, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_OSPlatformIdOffset = 0;
			_OSMajorVersionIdOffset = 0;
			_OSMinorVersionIdOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}
	}
}
