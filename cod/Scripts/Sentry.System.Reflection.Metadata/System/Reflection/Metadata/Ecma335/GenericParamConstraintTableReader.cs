using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct GenericParamConstraintTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsGenericParamTableRowRefSizeSmall;

		private readonly bool _IsTypeDefOrRefRefSizeSmall;

		private readonly int _OwnerOffset;

		private readonly int _ConstraintOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal GenericParamConstraintTableReader(int numberOfRows, bool declaredSorted, int genericParamTableRowRefSize, int typeDefOrRefRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsGenericParamTableRowRefSizeSmall = false;
			_IsTypeDefOrRefRefSizeSmall = false;
			_OwnerOffset = 0;
			_ConstraintOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal GenericParameterConstraintHandleCollection FindConstraintsForGenericParam(GenericParameterHandle genericParameter)
		{
			return default(GenericParameterConstraintHandleCollection);
		}

		private bool CheckSorted()
		{
			return false;
		}

		internal EntityHandle GetConstraint(GenericParameterConstraintHandle handle)
		{
			return default(EntityHandle);
		}

		internal GenericParameterHandle GetOwner(GenericParameterConstraintHandle handle)
		{
			return default(GenericParameterHandle);
		}
	}
}
