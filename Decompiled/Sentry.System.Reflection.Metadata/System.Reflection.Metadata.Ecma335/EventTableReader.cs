using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal struct EventTableReader
{
	internal int NumberOfRows = 0;

	private readonly bool _IsTypeDefOrRefRefSizeSmall = false;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly int _FlagsOffset = 0;

	private readonly int _NameOffset = 0;

	private readonly int _EventTypeOffset = 0;

	internal readonly int RowSize = 0;

	internal MemoryBlock Block = default;

	internal EventTableReader(int numberOfRows, int typeDefOrRefRefSize, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal EventAttributes GetFlags(EventDefinitionHandle handle)
	{
		return EventAttributes.None;
	}

	internal StringHandle GetName(EventDefinitionHandle handle)
	{
		return default;
	}

	internal EntityHandle GetEventType(EventDefinitionHandle handle)
	{
		return default;
	}
}
