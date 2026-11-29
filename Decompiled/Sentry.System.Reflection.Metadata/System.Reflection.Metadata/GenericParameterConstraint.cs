namespace System.Reflection.Metadata;

internal readonly struct GenericParameterConstraint
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private GenericParameterConstraintHandle Handle => default;

	public GenericParameterHandle Parameter => default;

	public EntityHandle Type => default;

	internal GenericParameterConstraint(MetadataReader reader, GenericParameterConstraintHandle handle)
	{
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}
}
