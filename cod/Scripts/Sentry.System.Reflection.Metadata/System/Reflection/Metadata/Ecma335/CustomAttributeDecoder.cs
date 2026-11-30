using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[IsReadOnly]
	internal struct CustomAttributeDecoder<TType>
	{
		private struct ArgumentTypeInfo
		{
			public TType Type;

			public TType ElementType;

			public SerializationTypeCode TypeCode;

			public SerializationTypeCode ElementTypeCode;
		}

		private readonly ICustomAttributeTypeProvider<TType> _provider;

		private readonly System.Reflection.Metadata.MetadataReader _reader;

		[NullableContext(1)]
		public CustomAttributeDecoder(ICustomAttributeTypeProvider<TType> provider, System.Reflection.Metadata.MetadataReader reader)
		{
			_provider = null;
			_reader = null;
		}

		public CustomAttributeValue<TType> DecodeValue(EntityHandle constructor, System.Reflection.Metadata.BlobHandle value)
		{
			return default(CustomAttributeValue<TType>);
		}

		private System.Collections.Immutable.ImmutableArray<CustomAttributeTypedArgument<TType>> DecodeFixedArguments(ref System.Reflection.Metadata.BlobReader signatureReader, ref System.Reflection.Metadata.BlobReader valueReader, int count)
		{
			return default(System.Collections.Immutable.ImmutableArray<CustomAttributeTypedArgument<TType>>);
		}

		private System.Collections.Immutable.ImmutableArray<CustomAttributeNamedArgument<TType>> DecodeNamedArguments(ref System.Reflection.Metadata.BlobReader valueReader)
		{
			return default(System.Collections.Immutable.ImmutableArray<CustomAttributeNamedArgument<TType>>);
		}

		private ArgumentTypeInfo DecodeFixedArgumentType(ref System.Reflection.Metadata.BlobReader signatureReader, bool isElementType = false)
		{
			return default(ArgumentTypeInfo);
		}

		private ArgumentTypeInfo DecodeNamedArgumentType(ref System.Reflection.Metadata.BlobReader valueReader, bool isElementType = false)
		{
			return default(ArgumentTypeInfo);
		}

		private CustomAttributeTypedArgument<TType> DecodeArgument(ref System.Reflection.Metadata.BlobReader valueReader, ArgumentTypeInfo info)
		{
			return default(CustomAttributeTypedArgument<TType>);
		}

		private System.Collections.Immutable.ImmutableArray<CustomAttributeTypedArgument<TType>>? DecodeArrayArgument(ref System.Reflection.Metadata.BlobReader blobReader, ArgumentTypeInfo info)
		{
			return null;
		}

		private TType GetTypeFromHandle(EntityHandle handle)
		{
			return default(TType);
		}
	}
}
