using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct FieldTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly bool _IsBlobHeapRefSizeSmall = false;

	private readonly int _FlagsOffset = 0;

	private readonly int _NameOffset = 0;

	private readonly int _SignatureOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal FieldTableReader(int numberOfRows, int stringHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal StringHandle GetName(FieldDefinitionHandle handle)
	{
		return default;
	}

	internal FieldAttributes GetFlags(FieldDefinitionHandle handle)
	{
		return FieldAttributes.PrivateScope;
	}

	internal BlobHandle GetSignature(FieldDefinitionHandle handle)
	{
		return default;
	}
}
