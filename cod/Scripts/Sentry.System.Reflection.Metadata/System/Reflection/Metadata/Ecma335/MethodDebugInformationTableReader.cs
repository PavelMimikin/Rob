using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct MethodDebugInformationTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _isDocumentRefSmall;

		private readonly bool _isBlobHeapRefSizeSmall;

		private const int DocumentOffset = 0;

		private readonly int _sequencePointsOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal MethodDebugInformationTableReader(int numberOfRows, int documentRefSize, int blobHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_isDocumentRefSmall = false;
			_isBlobHeapRefSizeSmall = false;
			_sequencePointsOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal System.Reflection.Metadata.DocumentHandle GetDocument(System.Reflection.Metadata.MethodDebugInformationHandle handle)
		{
			return default(System.Reflection.Metadata.DocumentHandle);
		}

		internal System.Reflection.Metadata.BlobHandle GetSequencePoints(System.Reflection.Metadata.MethodDebugInformationHandle handle)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}
	}
}
