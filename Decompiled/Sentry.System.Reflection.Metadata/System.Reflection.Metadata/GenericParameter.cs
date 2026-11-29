namespace System.Reflection.Metadata;

internal readonly struct GenericParameter
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private GenericParameterHandle Handle => default;

	public EntityHandle Parent => default;

	public GenericParameterAttributes Attributes => GenericParameterAttributes.None;

	public int Index => 0;

	public StringHandle Name => default;

	internal GenericParameter(MetadataReader reader, GenericParameterHandle handle)
	{
	}

	public GenericParameterConstraintHandleCollection GetConstraints()
	{
		return default;
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}
}
