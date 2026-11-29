using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct AssemblyRefProcessorTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsAssemblyRefTableRowSizeSmall = false;

	private readonly int _ProcessorOffset = 0;

	private readonly int _AssemblyRefOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal AssemblyRefProcessorTableReader(int numberOfRows, int assemblyRefTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}
}
