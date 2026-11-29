using System.Collections.Immutable;

namespace System.Reflection.Metadata;

internal readonly struct StandaloneSignature
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private StandaloneSignatureHandle Handle => default;

	public BlobHandle Signature => default;

	internal StandaloneSignature(MetadataReader reader, StandaloneSignatureHandle handle)
	{
	}

	public MethodSignature<TType> DecodeMethodSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) where TType : notnull where TGenericContext : notnull
	{
		return default;
	}

	public ImmutableArray<TType> DecodeLocalSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) where TType : notnull where TGenericContext : notnull
	{
		return default;
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}

	public StandaloneSignatureKind GetKind()
	{
		return StandaloneSignatureKind.Method;
	}
}
