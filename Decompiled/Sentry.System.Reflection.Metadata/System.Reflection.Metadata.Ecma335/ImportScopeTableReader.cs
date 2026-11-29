using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct ImportScopeTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _isImportScopeRefSizeSmall = false;

	private readonly bool _isBlobHeapRefSizeSmall = false;

	private const int ParentOffset = 0;

	private readonly int _importsOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal ImportScopeTableReader(int numberOfRows, int importScopeRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal ImportScopeHandle GetParent(ImportScopeHandle handle)
	{
		return default;
	}

	internal BlobHandle GetImports(ImportScopeHandle handle)
	{
		return default;
	}
}
