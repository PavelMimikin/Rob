namespace System.Reflection.Metadata;

internal readonly struct LocalVariable
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private LocalVariableHandle Handle => default;

	public LocalVariableAttributes Attributes => LocalVariableAttributes.None;

	public int Index => 0;

	public StringHandle Name => default;

	internal LocalVariable(MetadataReader reader, LocalVariableHandle handle)
	{
	}
}
