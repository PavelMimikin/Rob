using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct ExportedTypeTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsImplementationRefSizeSmall = false;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly int _FlagsOffset = 0;

	private readonly int _TypeDefIdOffset = 0;

	private readonly int _TypeNameOffset = 0;

	private readonly int _TypeNamespaceOffset = 0;

	private readonly int _ImplementationOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal ExportedTypeTableReader(int numberOfRows, int implementationRefSize, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal StringHandle GetTypeName(int rowId)
	{
		return default;
	}

	internal StringHandle GetTypeNamespaceString(int rowId)
	{
		return default;
	}

	internal NamespaceDefinitionHandle GetTypeNamespace(int rowId)
	{
		return default;
	}

	internal EntityHandle GetImplementation(int rowId)
	{
		return default;
	}

	internal TypeAttributes GetFlags(int rowId)
	{
		return TypeAttributes.NotPublic;
	}

	internal int GetTypeDefId(int rowId)
	{
		return 0;
	}

	internal int GetNamespace(int rowId)
	{
		return 0;
	}
}
