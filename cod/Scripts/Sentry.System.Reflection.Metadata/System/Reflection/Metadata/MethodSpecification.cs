using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct MethodSpecification
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private MethodSpecificationHandle Handle
		{
			get
			{
				return default(MethodSpecificationHandle);
			}
		}

		public EntityHandle Method
		{
			get
			{
				return default(EntityHandle);
			}
		}

		public System.Reflection.Metadata.BlobHandle Signature
		{
			get
			{
				return default(System.Reflection.Metadata.BlobHandle);
			}
		}

		internal MethodSpecification(System.Reflection.Metadata.MetadataReader reader, MethodSpecificationHandle handle)
		{
			_reader = null;
			_rowId = 0;
		}

		public System.Collections.Immutable.ImmutableArray<TType> DecodeSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext)
		{
			return default(System.Collections.Immutable.ImmutableArray<TType>);
		}

		public CustomAttributeHandleCollection GetCustomAttributes()
		{
			return default(CustomAttributeHandleCollection);
		}
	}
}
