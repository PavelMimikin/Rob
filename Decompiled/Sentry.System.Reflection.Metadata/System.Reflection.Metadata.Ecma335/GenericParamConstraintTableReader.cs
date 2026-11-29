using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct GenericParamConstraintTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsGenericParamTableRowRefSizeSmall = false;

	private readonly bool _IsTypeDefOrRefRefSizeSmall = false;

	private readonly int _OwnerOffset = 0;

	private readonly int _ConstraintOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal GenericParamConstraintTableReader(int numberOfRows, bool declaredSorted, int genericParamTableRowRefSize, int typeDefOrRefRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal GenericParameterConstraintHandleCollection FindConstraintsForGenericParam(GenericParameterHandle genericParameter)
	{
		return default;
	}

	private bool CheckSorted()
	{
		return false;
	}

	internal EntityHandle GetConstraint(GenericParameterConstraintHandle handle)
	{
		return default;
	}

	internal GenericParameterHandle GetOwner(GenericParameterConstraintHandle handle)
	{
		return default;
	}
}
