using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct MethodImplTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _IsTypeDefTableRowRefSizeSmall;

		private readonly bool _IsMethodDefOrRefRefSizeSmall;

		private readonly int _ClassOffset;

		private readonly int _MethodBodyOffset;

		private readonly int _MethodDeclarationOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal MethodImplTableReader(int numberOfRows, bool declaredSorted, int typeDefTableRowRefSize, int methodDefOrRefRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_IsTypeDefTableRowRefSizeSmall = false;
			_IsMethodDefOrRefRefSizeSmall = false;
			_ClassOffset = 0;
			_MethodBodyOffset = 0;
			_MethodDeclarationOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal TypeDefinitionHandle GetClass(MethodImplementationHandle handle)
		{
			return default(TypeDefinitionHandle);
		}

		internal EntityHandle GetMethodBody(MethodImplementationHandle handle)
		{
			return default(EntityHandle);
		}

		internal EntityHandle GetMethodDeclaration(MethodImplementationHandle handle)
		{
			return default(EntityHandle);
		}

		internal void GetMethodImplRange(TypeDefinitionHandle typeDef, out int firstImplRowId, out int lastImplRowId)
		{
			firstImplRowId = default(int);
			lastImplRowId = default(int);
		}

		private bool CheckSorted()
		{
			return false;
		}
	}
}
