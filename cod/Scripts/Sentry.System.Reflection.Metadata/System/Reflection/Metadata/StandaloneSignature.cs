using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct StandaloneSignature
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private StandaloneSignatureHandle Handle
		{
			get
			{
				return default(StandaloneSignatureHandle);
			}
		}

		public System.Reflection.Metadata.BlobHandle Signature
		{
			get
			{
				return default(System.Reflection.Metadata.BlobHandle);
			}
		}

		internal StandaloneSignature(System.Reflection.Metadata.MetadataReader reader, StandaloneSignatureHandle handle)
		{
			_reader = null;
			_rowId = 0;
		}

		public MethodSignature<TType> DecodeMethodSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext)
		{
			return default(MethodSignature<TType>);
		}

		public System.Collections.Immutable.ImmutableArray<TType> DecodeLocalSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext)
		{
			return default(System.Collections.Immutable.ImmutableArray<TType>);
		}

		public CustomAttributeHandleCollection GetCustomAttributes()
		{
			return default(CustomAttributeHandleCollection);
		}

		public StandaloneSignatureKind GetKind()
		{
			return StandaloneSignatureKind.Method;
		}
	}
}
