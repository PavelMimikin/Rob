using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct ExportedTypeTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsImplementationRefSizeSmall;

		private readonly bool _IsStringHeapRefSizeSmall;

		private readonly int _FlagsOffset;

		private readonly int _TypeDefIdOffset;

		private readonly int _TypeNameOffset;

		private readonly int _TypeNamespaceOffset;

		private readonly int _ImplementationOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal ExportedTypeTableReader(int numberOfRows, int implementationRefSize, int stringHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsImplementationRefSizeSmall = false;
			_IsStringHeapRefSizeSmall = false;
			_FlagsOffset = 0;
			_TypeDefIdOffset = 0;
			_TypeNameOffset = 0;
			_TypeNamespaceOffset = 0;
			_ImplementationOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal StringHandle GetTypeName(int rowId)
		{
			return default(StringHandle);
		}

		internal StringHandle GetTypeNamespaceString(int rowId)
		{
			return default(StringHandle);
		}

		internal NamespaceDefinitionHandle GetTypeNamespace(int rowId)
		{
			return default(NamespaceDefinitionHandle);
		}

		internal EntityHandle GetImplementation(int rowId)
		{
			return default(EntityHandle);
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
}
