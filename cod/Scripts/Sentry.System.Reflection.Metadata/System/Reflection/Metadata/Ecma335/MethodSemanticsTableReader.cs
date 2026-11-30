using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct MethodSemanticsTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsMethodTableRowRefSizeSmall;

		private readonly bool _IsHasSemanticRefSizeSmall;

		private readonly int _SemanticsFlagOffset;

		private readonly int _MethodOffset;

		private readonly int _AssociationOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal MethodSemanticsTableReader(int numberOfRows, bool declaredSorted, int methodTableRowRefSize, int hasSemanticRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsMethodTableRowRefSizeSmall = false;
			_IsHasSemanticRefSizeSmall = false;
			_SemanticsFlagOffset = 0;
			_MethodOffset = 0;
			_AssociationOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal System.Reflection.Metadata.MethodDefinitionHandle GetMethod(int rowId)
		{
			return default(System.Reflection.Metadata.MethodDefinitionHandle);
		}

		internal System.Reflection.MethodSemanticsAttributes GetSemantics(int rowId)
		{
			return (System.Reflection.MethodSemanticsAttributes)0;
		}

		internal EntityHandle GetAssociation(int rowId)
		{
			return default(EntityHandle);
		}

		internal int FindSemanticMethodsForEvent(EventDefinitionHandle eventDef, out ushort methodCount)
		{
			methodCount = default(ushort);
			return 0;
		}

		internal int FindSemanticMethodsForProperty(PropertyDefinitionHandle propertyDef, out ushort methodCount)
		{
			methodCount = default(ushort);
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
}
