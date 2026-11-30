using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct LocalConstantTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _isStringHeapRefSizeSmall;

		private readonly bool _isBlobHeapRefSizeSmall;

		private const int NameOffset = 0;

		private readonly int _signatureOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal LocalConstantTableReader(int numberOfRows, int stringHeapRefSize, int blobHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_isStringHeapRefSizeSmall = false;
			_isBlobHeapRefSizeSmall = false;
			_signatureOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal StringHandle GetName(LocalConstantHandle handle)
		{
			return default(StringHandle);
		}

		internal System.Reflection.Metadata.BlobHandle GetSignature(LocalConstantHandle handle)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}
	}
}
