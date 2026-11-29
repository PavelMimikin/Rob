using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct AssemblyRefTableReader
{
	internal readonly int NumberOfNonVirtualRows = 0;

	internal readonly int NumberOfVirtualRows = 0;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly bool _IsBlobHeapRefSizeSmall = false;

	private readonly int _MajorVersionOffset = 0;

	private readonly int _MinorVersionOffset = 0;

	private readonly int _BuildNumberOffset = 0;

	private readonly int _RevisionNumberOffset = 0;

	private readonly int _FlagsOffset = 0;

	private readonly int _PublicKeyOrTokenOffset = 0;

	private readonly int _NameOffset = 0;

	private readonly int _CultureOffset = 0;

	private readonly int _HashValueOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal AssemblyRefTableReader(int numberOfRows, int stringHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset, MetadataKind metadataKind)
	{
	}

	internal Version GetVersion(int rowId)
	{
		return null;
	}

	internal AssemblyFlags GetFlags(int rowId)
	{
		return (AssemblyFlags)0;
	}

	internal BlobHandle GetPublicKeyOrToken(int rowId)
	{
		return default;
	}

	internal StringHandle GetName(int rowId)
	{
		return default;
	}

	internal StringHandle GetCulture(int rowId)
	{
		return default;
	}

	internal BlobHandle GetHashValue(int rowId)
	{
		return default;
	}
}
