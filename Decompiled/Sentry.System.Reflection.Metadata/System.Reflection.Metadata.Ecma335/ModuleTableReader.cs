using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct ModuleTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly bool _IsGUIDHeapRefSizeSmall = false;

	private readonly int _GenerationOffset = 0;

	private readonly int _NameOffset = 0;

	private readonly int _MVIdOffset = 0;

	private readonly int _EnCIdOffset = 0;

	private readonly int _EnCBaseIdOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal ModuleTableReader(int numberOfRows, int stringHeapRefSize, int guidHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal ushort GetGeneration()
	{
		return 0;
	}

	internal StringHandle GetName()
	{
		return default;
	}

	internal GuidHandle GetMvid()
	{
		return default;
	}

	internal GuidHandle GetEncId()
	{
		return default;
	}

	internal GuidHandle GetEncBaseId()
	{
		return default;
	}
}
