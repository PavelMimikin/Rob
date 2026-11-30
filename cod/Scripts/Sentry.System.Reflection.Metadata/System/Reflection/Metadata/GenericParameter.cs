using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct GenericParameter
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private GenericParameterHandle Handle
		{
			get
			{
				return default(GenericParameterHandle);
			}
		}

		public EntityHandle Parent
		{
			get
			{
				return default(EntityHandle);
			}
		}

		public GenericParameterAttributes Attributes
		{
			get
			{
				return GenericParameterAttributes.None;
			}
		}

		public int Index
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
		internal GenericParameter(System.Reflection.Metadata.MetadataReader reader, GenericParameterHandle handle)
		{
			_reader = null;
			_rowId = 0;
		}

		public GenericParameterConstraintHandleCollection GetConstraints()
		{
			return default(GenericParameterConstraintHandleCollection);
		}

		public CustomAttributeHandleCollection GetCustomAttributes()
		{
			return default(CustomAttributeHandleCollection);
		}
	}
}
