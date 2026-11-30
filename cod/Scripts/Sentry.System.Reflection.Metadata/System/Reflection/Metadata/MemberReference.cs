using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct MemberReference
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly uint _treatmentAndRowId;

		private int RowId
		{
			get
			{
				return 0;
			}
		}

		private MemberRefTreatment Treatment
		{
			get
			{
				return MemberRefTreatment.None;
			}
		}

		private MemberReferenceHandle Handle
		{
			get
			{
				return default(MemberReferenceHandle);
			}
		}

		public EntityHandle Parent
		{
			get
			{
				return default(EntityHandle);
			}
		}

		public StringHandle Name
		{
			get
			{
				return default(StringHandle);
			}
		}

		public System.Reflection.Metadata.BlobHandle Signature
		{
			get
			{
				return default(System.Reflection.Metadata.BlobHandle);
			}
		}

		internal MemberReference(System.Reflection.Metadata.MetadataReader reader, uint treatmentAndRowId)
		{
			_reader = null;
			_treatmentAndRowId = 0u;
		}

		public TType DecodeFieldSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext)
		{
			return default(TType);
		}

		public MethodSignature<TType> DecodeMethodSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext)
		{
			return default(MethodSignature<TType>);
		}

		public MemberReferenceKind GetKind()
		{
			return MemberReferenceKind.Method;
		}

		public CustomAttributeHandleCollection GetCustomAttributes()
		{
			return default(CustomAttributeHandleCollection);
		}

		private EntityHandle GetProjectedParent()
		{
			return default(EntityHandle);
		}

		private StringHandle GetProjectedName()
		{
			return default(StringHandle);
		}

		private System.Reflection.Metadata.BlobHandle GetProjectedSignature()
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}
	}
}
