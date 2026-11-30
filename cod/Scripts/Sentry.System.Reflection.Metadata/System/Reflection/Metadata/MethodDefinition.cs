using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct MethodDefinition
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

		private MethodDefTreatment Treatment
		{
			get
			{
				return MethodDefTreatment.None;
			}
		}

		private System.Reflection.Metadata.MethodDefinitionHandle Handle
		{
			get
			{
				return default(System.Reflection.Metadata.MethodDefinitionHandle);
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

		public int RelativeVirtualAddress
		{
			get
			{
				return 0;
			}
		}

		public MethodAttributes Attributes
		{
			get
			{
				return MethodAttributes.PrivateScope;
			}
		}

		public MethodImplAttributes ImplAttributes
		{
			get
			{
				return MethodImplAttributes.IL;
			}
		}

		internal MethodDefinition(System.Reflection.Metadata.MetadataReader reader, uint treatmentAndRowId)
		{
			_reader = null;
			_treatmentAndRowId = 0u;
		}

		public MethodSignature<TType> DecodeSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext)
		{
			return default(MethodSignature<TType>);
		}

		public TypeDefinitionHandle GetDeclaringType()
		{
			return default(TypeDefinitionHandle);
		}

		public ParameterHandleCollection GetParameters()
		{
			return default(ParameterHandleCollection);
		}

		public GenericParameterHandleCollection GetGenericParameters()
		{
			return default(GenericParameterHandleCollection);
		}

		public MethodImport GetImport()
		{
			return default(MethodImport);
		}

		public CustomAttributeHandleCollection GetCustomAttributes()
		{
			return default(CustomAttributeHandleCollection);
		}

		public DeclarativeSecurityAttributeHandleCollection GetDeclarativeSecurityAttributes()
		{
			return default(DeclarativeSecurityAttributeHandleCollection);
		}

		private StringHandle GetProjectedName()
		{
			return default(StringHandle);
		}

		private MethodAttributes GetProjectedFlags()
		{
			return MethodAttributes.PrivateScope;
		}

		private MethodImplAttributes GetProjectedImplFlags()
		{
			return MethodImplAttributes.IL;
		}

		private System.Reflection.Metadata.BlobHandle GetProjectedSignature()
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		private int GetProjectedRelativeVirtualAddress()
		{
			return 0;
		}
	}
}
