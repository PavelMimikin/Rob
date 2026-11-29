namespace System.Reflection.Metadata;

internal readonly struct LocalConstant
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private LocalConstantHandle Handle => default;

	public StringHandle Name => default;

	public BlobHandle Signature => default;

	internal LocalConstant(MetadataReader reader, LocalConstantHandle handle)
	{
	}
}
