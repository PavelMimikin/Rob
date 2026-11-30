using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct StandAloneSigTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsBlobHeapRefSizeSmall;

		private readonly int _SignatureOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal StandAloneSigTableReader(int numberOfRows, int blobHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsBlobHeapRefSizeSmall = false;
			_SignatureOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal System.Reflection.Metadata.BlobHandle GetSignature(int rowId)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}
	}
}
