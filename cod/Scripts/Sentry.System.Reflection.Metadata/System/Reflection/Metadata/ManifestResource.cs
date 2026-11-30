using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct ManifestResource
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private ManifestResourceHandle Handle
		{
			get
			{
				return default(ManifestResourceHandle);
			}
		}

		public long Offset
		{
			get
			{
				return 0L;
			}
		}

		public ManifestResourceAttributes Attributes
		{
			get
			{
				return (ManifestResourceAttributes)0;
			}
		}

		public StringHandle Name
		{
			get
			{
				return default(StringHandle);
			}
		}

		public EntityHandle Implementation
		{
			get
			{
				return default(EntityHandle);
			}
		}

		[NullableContext(1)]
		internal ManifestResource(System.Reflection.Metadata.MetadataReader reader, ManifestResourceHandle handle)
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
