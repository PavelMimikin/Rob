using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct ImportScopeTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _isImportScopeRefSizeSmall;

		private readonly bool _isBlobHeapRefSizeSmall;

		private const int ParentOffset = 0;

		private readonly int _importsOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal ImportScopeTableReader(int numberOfRows, int importScopeRefSize, int blobHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_isImportScopeRefSizeSmall = false;
			_isBlobHeapRefSizeSmall = false;
			_importsOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal ImportScopeHandle GetParent(ImportScopeHandle handle)
		{
			return default(ImportScopeHandle);
		}

		internal System.Reflection.Metadata.BlobHandle GetImports(ImportScopeHandle handle)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}
	}
}
