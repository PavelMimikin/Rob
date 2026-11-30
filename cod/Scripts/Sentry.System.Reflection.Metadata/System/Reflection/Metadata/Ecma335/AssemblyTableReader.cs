using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct AssemblyTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsStringHeapRefSizeSmall;

		private readonly bool _IsBlobHeapRefSizeSmall;

		private readonly int _HashAlgIdOffset;

		private readonly int _MajorVersionOffset;

		private readonly int _MinorVersionOffset;

		private readonly int _BuildNumberOffset;

		private readonly int _RevisionNumberOffset;

		private readonly int _FlagsOffset;

		private readonly int _PublicKeyOffset;

		private readonly int _NameOffset;

		private readonly int _CultureOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal AssemblyTableReader(int numberOfRows, int stringHeapRefSize, int blobHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsStringHeapRefSizeSmall = false;
			_IsBlobHeapRefSizeSmall = false;
			_HashAlgIdOffset = 0;
			_MajorVersionOffset = 0;
			_MinorVersionOffset = 0;
			_BuildNumberOffset = 0;
			_RevisionNumberOffset = 0;
			_FlagsOffset = 0;
			_PublicKeyOffset = 0;
			_NameOffset = 0;
			_CultureOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal AssemblyHashAlgorithm GetHashAlgorithm()
		{
			return AssemblyHashAlgorithm.None;
		}

		[NullableContext(1)]
		internal Version GetVersion()
		{
			return null;
		}

		internal AssemblyFlags GetFlags()
		{
			return (AssemblyFlags)0;
		}

		internal System.Reflection.Metadata.BlobHandle GetPublicKey()
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		internal StringHandle GetName()
		{
			return default(StringHandle);
		}

		internal StringHandle GetCulture()
		{
			return default(StringHandle);
		}
	}
}
