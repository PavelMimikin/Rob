namespace System.Reflection.Metadata;

internal readonly struct LocalScope
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private LocalScopeHandle Handle => default;

	public MethodDefinitionHandle Method => default;

	public ImportScopeHandle ImportScope => default;

	public int StartOffset => 0;

	public int Length => 0;

	public int EndOffset => 0;

	internal LocalScope(MetadataReader reader, LocalScopeHandle handle)
	{
	}

	public LocalVariableHandleCollection GetLocalVariables()
	{
		return default;
	}

	public LocalConstantHandleCollection GetLocalConstants()
	{
		return default;
	}

	public LocalScopeHandleCollection.ChildrenEnumerator GetChildren()
	{
		return default;
	}
}
