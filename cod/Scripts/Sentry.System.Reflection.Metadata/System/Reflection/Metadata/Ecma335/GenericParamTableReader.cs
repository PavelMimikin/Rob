using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct GenericParamTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsTypeOrMethodDefRefSizeSmall;

		private readonly bool _IsStringHeapRefSizeSmall;

		private readonly int _NumberOffset;

		private readonly int _FlagsOffset;

		private readonly int _OwnerOffset;

		private readonly int _NameOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal GenericParamTableReader(int numberOfRows, bool declaredSorted, int typeOrMethodDefRefSize, int stringHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsTypeOrMethodDefRefSizeSmall = false;
			_IsStringHeapRefSizeSmall = false;
			_NumberOffset = 0;
			_FlagsOffset = 0;
			_OwnerOffset = 0;
			_NameOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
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
			return default(StringHandle);
		}

		internal EntityHandle GetOwner(GenericParameterHandle handle)
		{
			return default(EntityHandle);
		}

		internal GenericParameterHandleCollection FindGenericParametersForType(TypeDefinitionHandle typeDef)
		{
			return default(GenericParameterHandleCollection);
		}

		internal GenericParameterHandleCollection FindGenericParametersForMethod(System.Reflection.Metadata.MethodDefinitionHandle methodDef)
		{
			return default(GenericParameterHandleCollection);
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
}
