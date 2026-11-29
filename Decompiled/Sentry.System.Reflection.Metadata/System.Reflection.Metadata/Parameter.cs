namespace System.Reflection.Metadata;

internal readonly struct Parameter
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private ParameterHandle Handle => default;

	public ParameterAttributes Attributes => ParameterAttributes.None;

	public int SequenceNumber => 0;

	public StringHandle Name => default;

	internal Parameter(MetadataReader reader, ParameterHandle handle)
	{
	}

	public ConstantHandle GetDefaultValue()
	{
		return default;
	}

	public BlobHandle GetMarshallingDescriptor()
	{
		return default;
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}
}
