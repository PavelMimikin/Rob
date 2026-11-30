using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct Parameter
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private ParameterHandle Handle
		{
			get
			{
				return default(ParameterHandle);
			}
		}

		public ParameterAttributes Attributes
		{
			get
			{
				return ParameterAttributes.None;
			}
		}

		public int SequenceNumber
		{
			get
			{
				return 0;
			}
		}

		public StringHandle Name
		{
			get
			{
				return default(StringHandle);
			}
		}

		[NullableContext(1)]
		internal Parameter(System.Reflection.Metadata.MetadataReader reader, ParameterHandle handle)
		{
			_reader = null;
			_rowId = 0;
		}

		public ConstantHandle GetDefaultValue()
		{
			return default(ConstantHandle);
		}

		public System.Reflection.Metadata.BlobHandle GetMarshallingDescriptor()
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		public CustomAttributeHandleCollection GetCustomAttributes()
		{
			return default(CustomAttributeHandleCollection);
		}
	}
}
