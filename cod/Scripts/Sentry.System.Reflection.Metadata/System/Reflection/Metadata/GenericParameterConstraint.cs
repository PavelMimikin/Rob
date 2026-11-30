using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct GenericParameterConstraint
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private GenericParameterConstraintHandle Handle
		{
			get
			{
				return default(GenericParameterConstraintHandle);
			}
		}

		public GenericParameterHandle Parameter
		{
			get
			{
				return default(GenericParameterHandle);
			}
		}

		public EntityHandle Type
		{
			get
			{
				return default(EntityHandle);
			}
		}

		[NullableContext(1)]
		internal GenericParameterConstraint(System.Reflection.Metadata.MetadataReader reader, GenericParameterConstraintHandle handle)
		{
			_reader = null;
			_rowId = 0;
		}

		public CustomAttributeHandleCollection GetCustomAttributes()
		{
			return default(CustomAttributeHandleCollection);
		}
	}
}
