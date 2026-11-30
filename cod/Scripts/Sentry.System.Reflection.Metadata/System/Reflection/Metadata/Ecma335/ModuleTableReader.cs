using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct ModuleTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsStringHeapRefSizeSmall;

		private readonly bool _IsGUIDHeapRefSizeSmall;

		private readonly int _GenerationOffset;

		private readonly int _NameOffset;

		private readonly int _MVIdOffset;

		private readonly int _EnCIdOffset;

		private readonly int _EnCBaseIdOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal ModuleTableReader(int numberOfRows, int stringHeapRefSize, int guidHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsStringHeapRefSizeSmall = false;
			_IsGUIDHeapRefSizeSmall = false;
			_GenerationOffset = 0;
			_NameOffset = 0;
			_MVIdOffset = 0;
			_EnCIdOffset = 0;
			_EnCBaseIdOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal ushort GetGeneration()
		{
			return 0;
		}

		internal StringHandle GetName()
		{
			return default(StringHandle);
		}

		internal GuidHandle GetMvid()
		{
			return default(GuidHandle);
		}

		internal GuidHandle GetEncId()
		{
			return default(GuidHandle);
		}

		internal GuidHandle GetEncBaseId()
		{
			return default(GuidHandle);
		}
	}
}
