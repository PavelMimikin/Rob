using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct AssemblyRefTableReader
	{
		internal readonly int NumberOfNonVirtualRows;

		internal readonly int NumberOfVirtualRows;

		private readonly bool _IsStringHeapRefSizeSmall;

		private readonly bool _IsBlobHeapRefSizeSmall;

		private readonly int _MajorVersionOffset;

		private readonly int _MinorVersionOffset;

		private readonly int _BuildNumberOffset;

		private readonly int _RevisionNumberOffset;

		private readonly int _FlagsOffset;

		private readonly int _PublicKeyOrTokenOffset;

		private readonly int _NameOffset;

		private readonly int _CultureOffset;

		private readonly int _HashValueOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal AssemblyRefTableReader(int numberOfRows, int stringHeapRefSize, int blobHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset, System.Reflection.Metadata.MetadataKind metadataKind)
		{
			NumberOfNonVirtualRows = 0;
			NumberOfVirtualRows = 0;
			_IsStringHeapRefSizeSmall = false;
			_IsBlobHeapRefSizeSmall = false;
			_MajorVersionOffset = 0;
			_MinorVersionOffset = 0;
			_BuildNumberOffset = 0;
			_RevisionNumberOffset = 0;
			_FlagsOffset = 0;
			_PublicKeyOrTokenOffset = 0;
			_NameOffset = 0;
			_CultureOffset = 0;
			_HashValueOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		[NullableContext(1)]
		internal Version GetVersion(int rowId)
		{
			return null;
		}

		internal AssemblyFlags GetFlags(int rowId)
		{
			return (AssemblyFlags)0;
		}

		internal System.Reflection.Metadata.BlobHandle GetPublicKeyOrToken(int rowId)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		internal StringHandle GetName(int rowId)
		{
			return default(StringHandle);
		}

		internal StringHandle GetCulture(int rowId)
		{
			return default(StringHandle);
		}

		internal System.Reflection.Metadata.BlobHandle GetHashValue(int rowId)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}
	}
}
