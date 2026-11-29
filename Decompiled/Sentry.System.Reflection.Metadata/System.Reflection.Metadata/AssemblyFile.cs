namespace System.Reflection.Metadata;

internal readonly struct AssemblyFile
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private AssemblyFileHandle Handle => default;

	public bool ContainsMetadata => false;

	public StringHandle Name => default;

	public BlobHandle HashValue => default;

	internal AssemblyFile(MetadataReader reader, AssemblyFileHandle handle)
	{
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}
}
