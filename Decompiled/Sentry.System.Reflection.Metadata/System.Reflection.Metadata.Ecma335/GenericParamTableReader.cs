using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct GenericParamTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsTypeOrMethodDefRefSizeSmall = false;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly int _NumberOffset = 0;

	private readonly int _FlagsOffset = 0;

	private readonly int _OwnerOffset = 0;

	private readonly int _NameOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal GenericParamTableReader(int numberOfRows, bool declaredSorted, int typeOrMethodDefRefSize, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal ushort GetNumber(GenericParameterHandle handle)
	{
		return 0;
	}

	internal GenericParameterAttributes GetFlags(GenericParameterHandle handle)
	{
		return GenericParameterAttributes.None;
	}

	internal StringHandle GetName(GenericParameterHandle handle)
	{
		return default;
	}

	internal EntityHandle GetOwner(GenericParameterHandle handle)
	{
		return default;
	}

	internal GenericParameterHandleCollection FindGenericParametersForType(TypeDefinitionHandle typeDef)
	{
		return default;
	}

	internal GenericParameterHandleCollection FindGenericParametersForMethod(MethodDefinitionHandle methodDef)
	{
		return default;
	}

	private int BinarySearchTag(uint searchCodedTag, ref ushort genericParamCount)
	{
		return 0;
	}

	private bool CheckSorted()
	{
		return false;
	}
}
