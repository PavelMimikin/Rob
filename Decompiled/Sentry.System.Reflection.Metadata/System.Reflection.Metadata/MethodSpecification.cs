using System.Collections.Immutable;

namespace System.Reflection.Metadata;

internal readonly struct MethodSpecification
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private MethodSpecificationHandle Handle => default;

	public EntityHandle Method => default;

	public BlobHandle Signature => default;

	internal MethodSpecification(MetadataReader reader, MethodSpecificationHandle handle)
	{
	}

	public ImmutableArray<TType> DecodeSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) where TType : notnull where TGenericContext : notnull
	{
		return default;
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}
}
