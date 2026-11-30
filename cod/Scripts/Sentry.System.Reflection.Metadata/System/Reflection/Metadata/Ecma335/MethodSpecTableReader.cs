using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct MethodSpecTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsMethodDefOrRefRefSizeSmall;

		private readonly bool _IsBlobHeapRefSizeSmall;

		private readonly int _MethodOffset;

		private readonly int _InstantiationOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal MethodSpecTableReader(int numberOfRows, int methodDefOrRefRefSize, int blobHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsMethodDefOrRefRefSizeSmall = false;
			_IsBlobHeapRefSizeSmall = false;
			_MethodOffset = 0;
			_InstantiationOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal EntityHandle GetMethod(MethodSpecificationHandle handle)
		{
			return default(EntityHandle);
		}

		internal System.Reflection.Metadata.BlobHandle GetInstantiation(MethodSpecificationHandle handle)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}
	}
}
