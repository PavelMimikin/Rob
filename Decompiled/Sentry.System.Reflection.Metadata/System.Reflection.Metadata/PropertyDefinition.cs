namespace System.Reflection.Metadata;

internal readonly struct PropertyDefinition
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private PropertyDefinitionHandle Handle => default;

	public StringHandle Name => default;

	public PropertyAttributes Attributes => PropertyAttributes.None;

	public BlobHandle Signature => default;

	internal PropertyDefinition(MetadataReader reader, PropertyDefinitionHandle handle)
	{
	}

	public MethodSignature<TType> DecodeSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) where TType : notnull where TGenericContext : notnull
	{
		return default;
	}

	public ConstantHandle GetDefaultValue()
	{
		return default;
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}

	public PropertyAccessors GetAccessors()
	{
		return default;
	}
}
