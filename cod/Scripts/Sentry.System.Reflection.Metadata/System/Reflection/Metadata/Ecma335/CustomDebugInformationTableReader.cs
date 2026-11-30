using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct CustomDebugInformationTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _isHasCustomDebugInformationRefSizeSmall;

		private readonly bool _isGuidHeapRefSizeSmall;

		private readonly bool _isBlobHeapRefSizeSmall;

		private const int ParentOffset = 0;

		private readonly int _kindOffset;

		private readonly int _valueOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal CustomDebugInformationTableReader(int numberOfRows, bool declaredSorted, int hasCustomDebugInformationRefSize, int guidHeapRefSize, int blobHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_isHasCustomDebugInformationRefSizeSmall = false;
			_isGuidHeapRefSizeSmall = false;
			_isBlobHeapRefSizeSmall = false;
			_kindOffset = 0;
			_valueOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal EntityHandle GetParent(CustomDebugInformationHandle handle)
		{
			return default(EntityHandle);
		}

		internal GuidHandle GetKind(CustomDebugInformationHandle handle)
		{
			return default(GuidHandle);
		}

		internal System.Reflection.Metadata.BlobHandle GetValue(CustomDebugInformationHandle handle)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		internal void GetRange(EntityHandle parentHandle, out int firstImplRowId, out int lastImplRowId)
		{
			firstImplRowId = default(int);
			lastImplRowId = default(int);
		}
	}
}
