namespace System.Reflection.Metadata;

internal readonly struct ModuleReference
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private ModuleReferenceHandle Handle => default;

	public StringHandle Name => default;

	internal ModuleReference(MetadataReader reader, ModuleReferenceHandle handle)
	{
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}
}
