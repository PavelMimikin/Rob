using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct ImplMapTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsModuleRefTableRowRefSizeSmall;

		private readonly bool _IsMemberForwardRowRefSizeSmall;

		private readonly bool _IsStringHeapRefSizeSmall;

		private readonly int _FlagsOffset;

		private readonly int _MemberForwardedOffset;

		private readonly int _ImportNameOffset;

		private readonly int _ImportScopeOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal ImplMapTableReader(int numberOfRows, bool declaredSorted, int moduleRefTableRowRefSize, int memberForwardedRefSize, int stringHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsModuleRefTableRowRefSizeSmall = false;
			_IsMemberForwardRowRefSizeSmall = false;
			_IsStringHeapRefSizeSmall = false;
			_FlagsOffset = 0;
			_MemberForwardedOffset = 0;
			_ImportNameOffset = 0;
			_ImportScopeOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal MethodImport GetImport(int rowId)
		{
			return default(MethodImport);
		}

		internal EntityHandle GetMemberForwarded(int rowId)
		{
			return default(EntityHandle);
		}

		internal int FindImplForMethod(System.Reflection.Metadata.MethodDefinitionHandle methodDef)
		{
			return 0;
		}

		private int BinarySearchTag(uint searchCodedTag)
		{
			return 0;
		}

		private bool CheckSorted()
		{
			return false;
		}
	}
}
