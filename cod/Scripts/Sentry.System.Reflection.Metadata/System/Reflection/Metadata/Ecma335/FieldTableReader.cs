using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct FieldTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsStringHeapRefSizeSmall;

		private readonly bool _IsBlobHeapRefSizeSmall;

		private readonly int _FlagsOffset;

		private readonly int _NameOffset;

		private readonly int _SignatureOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal FieldTableReader(int numberOfRows, int stringHeapRefSize, int blobHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsStringHeapRefSizeSmall = false;
			_IsBlobHeapRefSizeSmall = false;
			_FlagsOffset = 0;
			_NameOffset = 0;
			_SignatureOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal StringHandle GetName(FieldDefinitionHandle handle)
		{
			return default(StringHandle);
		}

		internal FieldAttributes GetFlags(FieldDefinitionHandle handle)
		{
			return FieldAttributes.PrivateScope;
		}

		internal System.Reflection.Metadata.BlobHandle GetSignature(FieldDefinitionHandle handle)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}
	}
}
