using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct TypeRefTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsResolutionScopeRefSizeSmall;

		private readonly bool _IsStringHeapRefSizeSmall;

		private readonly int _ResolutionScopeOffset;

		private readonly int _NameOffset;

		private readonly int _NamespaceOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal TypeRefTableReader(int numberOfRows, int resolutionScopeRefSize, int stringHeapRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsResolutionScopeRefSizeSmall = false;
			_IsStringHeapRefSizeSmall = false;
			_ResolutionScopeOffset = 0;
			_NameOffset = 0;
			_NamespaceOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal EntityHandle GetResolutionScope(TypeReferenceHandle handle)
		{
			return default(EntityHandle);
		}

		internal StringHandle GetName(TypeReferenceHandle handle)
		{
			return default(StringHandle);
		}

		internal StringHandle GetNamespace(TypeReferenceHandle handle)
		{
			return default(StringHandle);
		}
	}
}
