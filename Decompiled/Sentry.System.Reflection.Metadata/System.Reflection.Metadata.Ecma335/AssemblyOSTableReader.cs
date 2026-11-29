using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct AssemblyOSTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly int _OSPlatformIdOffset = 0;

	private readonly int _OSMajorVersionIdOffset = 0;

	private readonly int _OSMinorVersionIdOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal AssemblyOSTableReader(int numberOfRows, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}
}
