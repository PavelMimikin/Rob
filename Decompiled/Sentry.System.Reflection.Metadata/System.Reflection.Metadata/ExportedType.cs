namespace System.Reflection.Metadata;

internal readonly struct ExportedType
{
	internal readonly MetadataReader reader = null;

	internal readonly int rowId = 0;

	private ExportedTypeHandle Handle => default;

	public TypeAttributes Attributes => TypeAttributes.NotPublic;

	public bool IsForwarder => false;

	public StringHandle Name => default;

	public StringHandle Namespace => default;

	public NamespaceDefinitionHandle NamespaceDefinition => default;

	public EntityHandle Implementation => default;

	internal ExportedType(MetadataReader reader, int rowId)
	{
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}
}
