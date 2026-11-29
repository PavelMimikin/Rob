using System.Collections.Immutable;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct SignatureDecoder<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, MetadataReader metadataReader, TGenericContext genericContext) where TType : notnull where TGenericContext : notnull
{
	private readonly ISignatureTypeProvider<TType, TGenericContext> _provider = null;

	private readonly MetadataReader _metadataReaderOpt = null;

	private readonly TGenericContext _genericContext = default;

	public TType DecodeType(ref BlobReader blobReader, bool allowTypeSpecifications = false)
	{
		return default;
	}

	private TType DecodeType(ref BlobReader blobReader, bool allowTypeSpecifications, int typeCode)
	{
		return default;
	}

	private ImmutableArray<TType> DecodeTypeSequence(ref BlobReader blobReader)
	{
		return default;
	}

	public MethodSignature<TType> DecodeMethodSignature(ref BlobReader blobReader)
	{
		return default;
	}

	public ImmutableArray<TType> DecodeMethodSpecificationSignature(ref BlobReader blobReader)
	{
		return default;
	}

	public ImmutableArray<TType> DecodeLocalSignature(ref BlobReader blobReader)
	{
		return default;
	}

	public TType DecodeFieldSignature(ref BlobReader blobReader)
	{
		return default;
	}

	private TType DecodeArrayType(ref BlobReader blobReader)
	{
		return default;
	}

	private TType DecodeGenericTypeInstance(ref BlobReader blobReader)
	{
		return default;
	}

	private TType DecodeModifiedType(ref BlobReader blobReader, bool isRequired)
	{
		return default;
	}

	private TType DecodeTypeHandle(ref BlobReader blobReader, byte rawTypeKind, bool allowTypeSpecifications)
	{
		return default;
	}

	private void CheckHeader(SignatureHeader header, SignatureKind expectedKind)
	{
	}

	private void CheckMethodOrPropertyHeader(SignatureHeader header)
	{
	}
}
