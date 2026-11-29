namespace System.Reflection.Metadata;

internal readonly struct TypeSpecification
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private TypeSpecificationHandle Handle => default;

	public BlobHandle Signature => default;

	internal TypeSpecification(MetadataReader reader, TypeSpecificationHandle handle)
	{
	}

	public TType DecodeSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) where TType : notnull where TGenericContext : notnull
	{
		return default;
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}
}
