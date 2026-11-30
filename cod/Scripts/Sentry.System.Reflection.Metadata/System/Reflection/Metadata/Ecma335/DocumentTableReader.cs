using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct DocumentTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _isGuidHeapRefSizeSmall;

		private readonly bool _isBlobHeapRefSizeSmall;

		private const int NameOffset = 0;

		private readonly int _hashAlgorithmOffset;

		private readonly int _hashOffset;

		private readonly int _languageOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal DocumentTableReader(int numberOfRows, int guidHeapRefSize, int blobHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_isGuidHeapRefSizeSmall = false;
			_isBlobHeapRefSizeSmall = false;
			_hashAlgorithmOffset = 0;
			_hashOffset = 0;
			_languageOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal System.Reflection.Metadata.DocumentNameBlobHandle GetName(System.Reflection.Metadata.DocumentHandle handle)
		{
			return default(System.Reflection.Metadata.DocumentNameBlobHandle);
		}

		internal GuidHandle GetHashAlgorithm(System.Reflection.Metadata.DocumentHandle handle)
		{
			return default(GuidHandle);
		}

		internal System.Reflection.Metadata.BlobHandle GetHash(System.Reflection.Metadata.DocumentHandle handle)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		internal GuidHandle GetLanguage(System.Reflection.Metadata.DocumentHandle handle)
		{
			return default(GuidHandle);
		}
	}
}
