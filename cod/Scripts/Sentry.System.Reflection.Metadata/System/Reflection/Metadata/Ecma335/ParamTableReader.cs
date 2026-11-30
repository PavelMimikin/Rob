using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct ParamTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsStringHeapRefSizeSmall;

		private readonly int _FlagsOffset;

		private readonly int _SequenceOffset;

		private readonly int _NameOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal ParamTableReader(int numberOfRows, int stringHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsStringHeapRefSizeSmall = false;
			_FlagsOffset = 0;
			_SequenceOffset = 0;
			_NameOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal ParameterAttributes GetFlags(ParameterHandle handle)
		{
			return ParameterAttributes.None;
		}

		internal ushort GetSequence(ParameterHandle handle)
		{
			return 0;
		}

		internal StringHandle GetName(ParameterHandle handle)
		{
			return default(StringHandle);
		}
	}
}
