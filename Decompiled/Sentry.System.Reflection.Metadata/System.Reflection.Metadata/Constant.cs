namespace System.Reflection.Metadata;

internal readonly struct Constant
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private ConstantHandle Handle => default;

	public ConstantTypeCode TypeCode => ConstantTypeCode.Invalid;

	public BlobHandle Value => default;

	public EntityHandle Parent => default;

	internal Constant(MetadataReader reader, int rowId)
	{
	}
}
