using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct DeclSecurityTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsHasDeclSecurityRefSizeSmall;

		private readonly bool _IsBlobHeapRefSizeSmall;

		private readonly int _ActionOffset;

		private readonly int _ParentOffset;

		private readonly int _PermissionSetOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal DeclSecurityTableReader(int numberOfRows, bool declaredSorted, int hasDeclSecurityRefSize, int blobHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsHasDeclSecurityRefSizeSmall = false;
			_IsBlobHeapRefSizeSmall = false;
			_ActionOffset = 0;
			_ParentOffset = 0;
			_PermissionSetOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal DeclarativeSecurityAction GetAction(int rowId)
		{
			return DeclarativeSecurityAction.None;
		}

		internal EntityHandle GetParent(int rowId)
		{
			return default(EntityHandle);
		}

		internal System.Reflection.Metadata.BlobHandle GetPermissionSet(int rowId)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		internal void GetAttributeRange(EntityHandle parentToken, out int firstImplRowId, out int lastImplRowId)
		{
			firstImplRowId = default(int);
			lastImplRowId = default(int);
		}

		private bool CheckSorted()
		{
			return false;
		}
	}
}
