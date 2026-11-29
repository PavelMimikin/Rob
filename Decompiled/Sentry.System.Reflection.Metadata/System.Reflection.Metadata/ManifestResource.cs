namespace System.Reflection.Metadata;

internal readonly struct ManifestResource
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private ManifestResourceHandle Handle => default;

	public long Offset => 0L;

	public ManifestResourceAttributes Attributes => (ManifestResourceAttributes)0;

	public StringHandle Name => default;

	public EntityHandle Implementation => default;

	internal ManifestResource(MetadataReader reader, ManifestResourceHandle handle)
	{
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}
}
