using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct SignatureDecoder<TType, TGenericContext>
	{
		private readonly ISignatureTypeProvider<TType, TGenericContext> _provider;

		private readonly System.Reflection.Metadata.MetadataReader _metadataReaderOpt;

		private readonly TGenericContext _genericContext;

		public SignatureDecoder(ISignatureTypeProvider<TType, TGenericContext> provider, System.Reflection.Metadata.MetadataReader metadataReader, TGenericContext genericContext)
		{
			_provider = null;
			_metadataReaderOpt = null;
			_genericContext = default(TGenericContext);
		}

		public TType DecodeType(ref System.Reflection.Metadata.BlobReader blobReader, bool allowTypeSpecifications = false)
		{
			return default(TType);
		}

		private TType DecodeType(ref System.Reflection.Metadata.BlobReader blobReader, bool allowTypeSpecifications, int typeCode)
		{
			return default(TType);
		}

		private System.Collections.Immutable.ImmutableArray<TType> DecodeTypeSequence(ref System.Reflection.Metadata.BlobReader blobReader)
		{
			return default(System.Collections.Immutable.ImmutableArray<TType>);
		}

		public MethodSignature<TType> DecodeMethodSignature(ref System.Reflection.Metadata.BlobReader blobReader)
		{
			return default(MethodSignature<TType>);
		}

		public System.Collections.Immutable.ImmutableArray<TType> DecodeMethodSpecificationSignature(ref System.Reflection.Metadata.BlobReader blobReader)
		{
			return default(System.Collections.Immutable.ImmutableArray<TType>);
		}

		public System.Collections.Immutable.ImmutableArray<TType> DecodeLocalSignature(ref System.Reflection.Metadata.BlobReader blobReader)
		{
			return default(System.Collections.Immutable.ImmutableArray<TType>);
		}

		public TType DecodeFieldSignature(ref System.Reflection.Metadata.BlobReader blobReader)
		{
			return default(TType);
		}

		private TType DecodeArrayType(ref System.Reflection.Metadata.BlobReader blobReader)
		{
			return default(TType);
		}

		private TType DecodeGenericTypeInstance(ref System.Reflection.Metadata.BlobReader blobReader)
		{
			return default(TType);
		}

		private TType DecodeModifiedType(ref System.Reflection.Metadata.BlobReader blobReader, bool isRequired)
		{
			return default(TType);
		}

		private TType DecodeTypeHandle(ref System.Reflection.Metadata.BlobReader blobReader, byte rawTypeKind, bool allowTypeSpecifications)
		{
			return default(TType);
		}

		private void CheckHeader(SignatureHeader header, SignatureKind expectedKind)
		{
		}

		private void CheckMethodOrPropertyHeader(SignatureHeader header)
		{
		}
	}
}
