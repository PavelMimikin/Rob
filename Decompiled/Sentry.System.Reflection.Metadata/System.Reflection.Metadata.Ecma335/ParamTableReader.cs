using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct ParamTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly int _FlagsOffset = 0;

	private readonly int _SequenceOffset = 0;

	private readonly int _NameOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal ParamTableReader(int numberOfRows, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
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
		return default;
	}
}
