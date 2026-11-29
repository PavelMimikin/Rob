using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct MethodTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsParamRefSizeSmall = false;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly bool _IsBlobHeapRefSizeSmall = false;

	private readonly int _RvaOffset = 0;

	private readonly int _ImplFlagsOffset = 0;

	private readonly int _FlagsOffset = 0;

	private readonly int _NameOffset = 0;

	private readonly int _SignatureOffset = 0;

	private readonly int _ParamListOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal MethodTableReader(int numberOfRows, int paramRefSize, int stringHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal int GetParamStart(int rowId)
	{
		return 0;
	}

	internal BlobHandle GetSignature(MethodDefinitionHandle handle)
	{
		return default;
	}

	internal int GetRva(MethodDefinitionHandle handle)
	{
		return 0;
	}

	internal StringHandle GetName(MethodDefinitionHandle handle)
	{
		return default;
	}

	internal MethodAttributes GetFlags(MethodDefinitionHandle handle)
	{
		return MethodAttributes.PrivateScope;
	}

	internal MethodImplAttributes GetImplFlags(MethodDefinitionHandle handle)
	{
		return MethodImplAttributes.IL;
	}
}
