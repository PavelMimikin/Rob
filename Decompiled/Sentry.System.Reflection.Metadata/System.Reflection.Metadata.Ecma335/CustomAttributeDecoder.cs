using System.Collections.Immutable;

namespace System.Reflection.Metadata.Ecma335;

internal readonly struct CustomAttributeDecoder<TType>(ICustomAttributeTypeProvider<TType> provider, MetadataReader reader)
{
	private struct ArgumentTypeInfo
	{
		public TType Type;

		public TType ElementType;

		public SerializationTypeCode TypeCode;

		public SerializationTypeCode ElementTypeCode;
	}

	private readonly ICustomAttributeTypeProvider<TType> _provider = null;

	private readonly MetadataReader _reader = null;

	public CustomAttributeValue<TType> DecodeValue(EntityHandle constructor, BlobHandle value)
	{
		return default;
	}

	private ImmutableArray<CustomAttributeTypedArgument<TType>> DecodeFixedArguments(ref BlobReader signatureReader, ref BlobReader valueReader, int count)
	{
		return default;
	}

	private ImmutableArray<CustomAttributeNamedArgument<TType>> DecodeNamedArguments(ref BlobReader valueReader)
	{
		return default;
	}

	private ArgumentTypeInfo DecodeFixedArgumentType(ref BlobReader signatureReader, bool isElementType = false)
	{
		return default;
	}

	private ArgumentTypeInfo DecodeNamedArgumentType(ref BlobReader valueReader, bool isElementType = false)
	{
		return default;
	}

	private CustomAttributeTypedArgument<TType> DecodeArgument(ref BlobReader valueReader, ArgumentTypeInfo info)
	{
		return default;
	}

	private ImmutableArray<CustomAttributeTypedArgument<TType>>? DecodeArrayArgument(ref BlobReader blobReader, ArgumentTypeInfo info)
	{
		return null;
	}

	private TType GetTypeFromHandle(EntityHandle handle)
	{
		return default;
	}
}
