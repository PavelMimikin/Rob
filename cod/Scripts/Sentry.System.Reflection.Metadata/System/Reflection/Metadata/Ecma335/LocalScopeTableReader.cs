using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct LocalScopeTableReader
	{
		internal readonly int NumberOfRows;

		private readonly bool _isMethodRefSmall;

		private readonly bool _isImportScopeRefSmall;

		private readonly bool _isLocalConstantRefSmall;

		private readonly bool _isLocalVariableRefSmall;

		private const int MethodOffset = 0;

		private readonly int _importScopeOffset;

		private readonly int _variableListOffset;

		private readonly int _constantListOffset;

		private readonly int _startOffsetOffset;

		private readonly int _lengthOffset;

		internal readonly int RowSize;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal LocalScopeTableReader(int numberOfRows, bool declaredSorted, int methodRefSize, int importScopeRefSize, int localVariableRefSize, int localConstantRefSize, System.Reflection.Internal.MemoryBlock containingBlock, int containingBlockOffset)
		{
			NumberOfRows = 0;
			_isMethodRefSmall = false;
			_isImportScopeRefSmall = false;
			_isLocalConstantRefSmall = false;
			_isLocalVariableRefSmall = false;
			_importScopeOffset = 0;
			_variableListOffset = 0;
			_constantListOffset = 0;
			_startOffsetOffset = 0;
			_lengthOffset = 0;
			RowSize = 0;
			Block = default(System.Reflection.Internal.MemoryBlock);
		}

		internal System.Reflection.Metadata.MethodDefinitionHandle GetMethod(int rowId)
		{
			return default(System.Reflection.Metadata.MethodDefinitionHandle);
		}

		internal ImportScopeHandle GetImportScope(LocalScopeHandle handle)
		{
			return default(ImportScopeHandle);
		}

		internal int GetVariableStart(int rowId)
		{
			return 0;
		}

		internal int GetConstantStart(int rowId)
		{
			return 0;
		}

		internal int GetStartOffset(int rowId)
		{
			return 0;
		}

		internal int GetLength(int rowId)
		{
			return 0;
		}

		internal int GetEndOffset(int rowId)
		{
			return 0;
		}

		internal void GetLocalScopeRange(int methodDefRid, out int firstScopeRowId, out int lastScopeRowId)
		{
			firstScopeRowId = default(int);
			lastScopeRowId = default(int);
		}
	}
}
