using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct ExportedType
	{
		internal readonly System.Reflection.Metadata.MetadataReader reader;

		internal readonly int rowId;

		private ExportedTypeHandle Handle
		{
			get
			{
				return default(ExportedTypeHandle);
			}
		}

		public TypeAttributes Attributes
		{
			get
			{
				return TypeAttributes.NotPublic;
			}
		}

		public bool IsForwarder
		{
			get
			{
				return false;
			}
		}

		public StringHandle Name
		{
			get
			{
				return default(StringHandle);
			}
		}

		public StringHandle Namespace
		{
			get
			{
				return default(StringHandle);
			}
		}

		public NamespaceDefinitionHandle NamespaceDefinition
		{
			get
			{
				return default(NamespaceDefinitionHandle);
			}
		}

		public EntityHandle Implementation
		{
			get
			{
				return default(EntityHandle);
			}
		}

		internal ExportedType(System.Reflection.Metadata.MetadataReader reader, int rowId)
		{
			this.reader = null;
			this.rowId = 0;
		}

		public CustomAttributeHandleCollection GetCustomAttributes()
		{
			return default(CustomAttributeHandleCollection);
		}
	}
}
