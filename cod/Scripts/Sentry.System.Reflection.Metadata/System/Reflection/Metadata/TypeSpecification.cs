using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct TypeSpecification
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private TypeSpecificationHandle Handle
		{
			get
			{
				return default(TypeSpecificationHandle);
			}
		}

		public System.Reflection.Metadata.BlobHandle Signature
		{
			get
			{
				return default(System.Reflection.Metadata.BlobHandle);
			}
		}

		internal TypeSpecification(System.Reflection.Metadata.MetadataReader reader, TypeSpecificationHandle handle)
		{
			_reader = null;
			_rowId = 0;
		}

		public TType DecodeSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext)
		{
			return default(TType);
		}

		public CustomAttributeHandleCollection GetCustomAttributes()
		{
			return default(CustomAttributeHandleCollection);
		}
	}
}
