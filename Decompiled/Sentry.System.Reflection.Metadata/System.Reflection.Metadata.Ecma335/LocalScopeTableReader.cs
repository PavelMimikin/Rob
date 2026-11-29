using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct LocalScopeTableReader
{
	internal readonly int NumberOfRows = 0;

	private readonly bool _isMethodRefSmall = false;

	private readonly bool _isImportScopeRefSmall = false;

	private readonly bool _isLocalConstantRefSmall = false;

	private readonly bool _isLocalVariableRefSmall = false;

	private const int MethodOffset = 0;

	private readonly int _importScopeOffset = 0;

	private readonly int _variableListOffset = 0;

	private readonly int _constantListOffset = 0;

	private readonly int _startOffsetOffset = 0;

	private readonly int _lengthOffset = 0;

	internal readonly int RowSize = 0;

	internal readonly MemoryBlock Block = default;

	internal LocalScopeTableReader(int numberOfRows, bool declaredSorted, int methodRefSize, int importScopeRefSize, int localVariableRefSize, int localConstantRefSize, MemoryBlock containingBlock, int containingBlockOffset)
	{
	}

	internal MethodDefinitionHandle GetMethod(int rowId)
	{
		return default;
	}

	internal ImportScopeHandle GetImportScope(LocalScopeHandle handle)
	{
		return default;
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
		firstScopeRowId = default;
		lastScopeRowId = default;
	}
}
