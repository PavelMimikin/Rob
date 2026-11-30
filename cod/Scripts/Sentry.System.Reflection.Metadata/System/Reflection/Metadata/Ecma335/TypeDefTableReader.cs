using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335
{
	internal struct TypeDefTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsFieldRefSizeSmall;

		private readonly bool _IsMethodRefSizeSmall;

		private readonly bool _IsTypeDefOrRefRefSizeSmall;

		private readonly bool _IsStringHeapRefSizeSmall;

		private readonly int _FlagsOffset;

		private readonly int _NameOffset;

		private readonly int _NamespaceOffset;

		private readonly int _ExtendsOffset;

		private readonly int _FieldListOffset;

		private readonly int _MethodListOffset;

		internal readonly int RowSize;

		internal System.Reflection.Internal.MemoryBlock Block;

		internal TypeDefTableReader(int numberOfRows, int fieldRefSize, int methodRefSize, int typeDefOrRefRefSize, int stringHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsFieldRefSizeSmall = false;
			_IsMethodRefSizeSmall = false;
			_IsTypeDefOrRefRefSizeSmall = false;
			_IsStringHeapRefSizeSmall = false;
			_FlagsOffset = 0;
			_NameOffset = 0;
			_NamespaceOffset = 0;
			_ExtendsOffset = 0;
			_FieldListOffset = 0;
			_MethodListOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal TypeAttributes GetFlags(TypeDefinitionHandle handle)
		{
			return TypeAttributes.NotPublic;
		}

		internal NamespaceDefinitionHandle GetNamespaceDefinition(TypeDefinitionHandle handle)
		{
			return default(NamespaceDefinitionHandle);
		}

		internal StringHandle GetNamespace(TypeDefinitionHandle handle)
		{
			return default(StringHandle);
		}

		internal StringHandle GetName(TypeDefinitionHandle handle)
		{
			return default(StringHandle);
		}

		internal EntityHandle GetExtends(TypeDefinitionHandle handle)
		{
			return default(EntityHandle);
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
			return default(TypeDefinitionHandle);
		}

		internal TypeDefinitionHandle FindTypeContainingField(int fieldDefOrPtrRowId, int numberOfFields)
		{
			return default(TypeDefinitionHandle);
		}
	}
}
