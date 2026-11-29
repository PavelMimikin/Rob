namespace System.Reflection.Metadata;

internal readonly struct MethodImplementation
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private MethodImplementationHandle Handle => default;

	public TypeDefinitionHandle Type => default;

	public EntityHandle MethodBody => default;

	public EntityHandle MethodDeclaration => default;

	internal MethodImplementation(MetadataReader reader, MethodImplementationHandle handle)
	{
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}
}
