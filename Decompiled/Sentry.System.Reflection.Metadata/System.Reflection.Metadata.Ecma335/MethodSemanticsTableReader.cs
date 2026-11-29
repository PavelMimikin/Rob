using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct MethodSemanticsTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsMethodTableRowRefSizeSmall = false;

	private readonly bool _IsHasSemanticRefSizeSmall = false;

	private readonly int _SemanticsFlagOffset = 0;

	private readonly int _MethodOffset = 0;

	private readonly int _AssociationOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal MethodSemanticsTableReader(int numberOfRows, bool declaredSorted, int methodTableRowRefSize, int hasSemanticRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal MethodDefinitionHandle GetMethod(int rowId)
	{
		return default;
	}

	internal MethodSemanticsAttributes GetSemantics(int rowId)
	{
		return (MethodSemanticsAttributes)0;
	}

	internal EntityHandle GetAssociation(int rowId)
	{
		return default;
	}

	internal int FindSemanticMethodsForEvent(EventDefinitionHandle eventDef, out ushort methodCount)
	{
		methodCount = default;
		return 0;
	}

	internal int FindSemanticMethodsForProperty(PropertyDefinitionHandle propertyDef, out ushort methodCount)
	{
		methodCount = default;
		return 0;
	}

	private int BinarySearchTag(uint searchCodedTag, ref ushort methodCount)
	{
		return 0;
	}

	private bool CheckSorted()
	{
		return false;
	}
}
