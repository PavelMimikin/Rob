using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct FieldDefinition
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

		private FieldDefTreatment Treatment
		{
			get
			{
				return FieldDefTreatment.None;
			}
		}

		private FieldDefinitionHandle Handle
		{
			get
			{
				return default(FieldDefinitionHandle);
			}
		}

		public StringHandle Name
		{
			get
			{
				return default(StringHandle);
			}
		}

		public FieldAttributes Attributes
		{
			get
			{
				return FieldAttributes.PrivateScope;
			}
		}

		public System.Reflection.Metadata.BlobHandle Signature
		{
			get
			{
				return default(System.Reflection.Metadata.BlobHandle);
			}
		}

		internal FieldDefinition(System.Reflection.Metadata.MetadataReader reader, uint treatmentAndRowId)
		{
			_reader = null;
			_treatmentAndRowId = 0u;
		}

		public TType DecodeSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext)
		{
			return default(TType);
		}

		public TypeDefinitionHandle GetDeclaringType()
		{
			return default(TypeDefinitionHandle);
		}

		public ConstantHandle GetDefaultValue()
		{
			return default(ConstantHandle);
		}

		public int GetRelativeVirtualAddress()
		{
			return 0;
		}

		public int GetOffset()
		{
			return 0;
		}

		public System.Reflection.Metadata.BlobHandle GetMarshallingDescriptor()
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		public CustomAttributeHandleCollection GetCustomAttributes()
		{
			return default(CustomAttributeHandleCollection);
		}

		private StringHandle GetProjectedName()
		{
			return default(StringHandle);
		}

		private FieldAttributes GetProjectedFlags()
		{
			return FieldAttributes.PrivateScope;
		}

		private System.Reflection.Metadata.BlobHandle GetProjectedSignature()
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}
	}
}
