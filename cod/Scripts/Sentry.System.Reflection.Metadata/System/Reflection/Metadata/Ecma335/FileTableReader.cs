using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct FileTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsStringHeapRefSizeSmall;

		private readonly bool _IsBlobHeapRefSizeSmall;

		private readonly int _FlagsOffset;

		private readonly int _NameOffset;

		private readonly int _HashValueOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal FileTableReader(int numberOfRows, int stringHeapRefSize, int blobHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsStringHeapRefSizeSmall = false;
			_IsBlobHeapRefSizeSmall = false;
			_FlagsOffset = 0;
			_NameOffset = 0;
			_HashValueOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal System.Reflection.Metadata.BlobHandle GetHashValue(AssemblyFileHandle handle)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		internal uint GetFlags(AssemblyFileHandle handle)
		{
			return 0u;
		}

		internal StringHandle GetName(AssemblyFileHandle handle)
		{
			return default(StringHandle);
		}
	}
}
