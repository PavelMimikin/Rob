using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct PropertyDefinition
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private PropertyDefinitionHandle Handle
		{
			get
			{
				return default(PropertyDefinitionHandle);
			}
		}

		public StringHandle Name
		{
			get
			{
				return default(StringHandle);
			}
		}

		public PropertyAttributes Attributes
		{
			get
			{
				return PropertyAttributes.None;
			}
		}

		public System.Reflection.Metadata.BlobHandle Signature
		{
			get
			{
				return default(System.Reflection.Metadata.BlobHandle);
			}
		}

		internal PropertyDefinition(System.Reflection.Metadata.MetadataReader reader, PropertyDefinitionHandle handle)
		{
			_reader = null;
			_rowId = 0;
		}

		public MethodSignature<TType> DecodeSignature<TType, TGenericContext>(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext)
		{
			return default(MethodSignature<TType>);
		}

		public ConstantHandle GetDefaultValue()
		{
			return default(ConstantHandle);
		}

		public CustomAttributeHandleCollection GetCustomAttributes()
		{
			return default(CustomAttributeHandleCollection);
		}

		public PropertyAccessors GetAccessors()
		{
			return default(PropertyAccessors);
		}
	}
}
