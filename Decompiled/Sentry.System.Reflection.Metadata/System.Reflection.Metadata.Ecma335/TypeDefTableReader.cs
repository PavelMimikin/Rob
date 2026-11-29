using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal struct TypeDefTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _IsFieldRefSizeSmall = false;

	private readonly bool _IsMethodRefSizeSmall = false;

	private readonly bool _IsTypeDefOrRefRefSizeSmall = false;

	private readonly bool _IsStringHeapRefSizeSmall = false;

	private readonly int _FlagsOffset = 0;

	private readonly int _NameOffset = 0;

	private readonly int _NamespaceOffset = 0;

	private readonly int _ExtendsOffset = 0;

	private readonly int _FieldListOffset = 0;

	private readonly int _MethodListOffset = 0;

	internal readonly int RowSize = 0;

	internal MemoryBlock Block = default;

	internal TypeDefTableReader(int numberOfRows, int fieldRefSize, int methodRefSize, int typeDefOrRefRefSize, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal TypeAttributes GetFlags(TypeDefinitionHandle handle)
	{
		return TypeAttributes.NotPublic;
	}

	internal NamespaceDefinitionHandle GetNamespaceDefinition(TypeDefinitionHandle handle)
	{
		return default;
	}

	internal StringHandle GetNamespace(TypeDefinitionHandle handle)
	{
		return default;
	}

	internal StringHandle GetName(TypeDefinitionHandle handle)
	{
		return default;
	}

	internal EntityHandle GetExtends(TypeDefinitionHandle handle)
	{
		return default;
	}

	internal int GetFieldStart(int rowId)
	{
		return 0;
	}

	internal int GetMethodStart(int rowId)
	{
		return 0;
	}

	internal TypeDefinitionHandle FindTypeContainingMethod(int methodDefOrPtrRowId, int numberOfMethods)
	{
		return default;
	}

	internal TypeDefinitionHandle FindTypeContainingField(int fieldDefOrPtrRowId, int numberOfFields)
	{
		return default;
	}
}
