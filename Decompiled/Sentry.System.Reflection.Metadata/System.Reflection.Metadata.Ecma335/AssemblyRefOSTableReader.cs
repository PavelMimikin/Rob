using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct AssemblyRefOSTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsAssemblyRefTableRowRefSizeSmall = false;

	private readonly int _OSPlatformIdOffset = 0;

	private readonly int _OSMajorVersionIdOffset = 0;

	private readonly int _OSMinorVersionIdOffset = 0;

	private readonly int _AssemblyRefOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal AssemblyRefOSTableReader(int numberOfRows, int assemblyRefTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}
}
