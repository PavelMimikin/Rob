using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335
{
	internal struct EventTableReader
	{
		internal int NumberOfRows;

		private readonly bool _IsTypeDefOrRefRefSizeSmall;

		private readonly bool _IsStringHeapRefSizeSmall;

		private readonly int _FlagsOffset;

		private readonly int _NameOffset;

		private readonly int _EventTypeOffset;

		internal readonly int RowSize;

		internal System.Reflection.Internal.MemoryBlock Block;

		internal EventTableReader(int numberOfRows, int typeDefOrRefRefSize, int stringHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsTypeDefOrRefRefSizeSmall = false;
			_IsStringHeapRefSizeSmall = false;
			_FlagsOffset = 0;
			_NameOffset = 0;
			_EventTypeOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal EventAttributes GetFlags(EventDefinitionHandle handle)
		{
			return EventAttributes.None;
		}

		internal StringHandle GetName(EventDefinitionHandle handle)
		{
			return default(StringHandle);
		}

		internal EntityHandle GetEventType(EventDefinitionHandle handle)
		{
			return default(EntityHandle);
		}
	}
}
