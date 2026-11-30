using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct AssemblyFile
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private AssemblyFileHandle Handle
		{
			get
			{
				return default(AssemblyFileHandle);
			}
		}

		public bool ContainsMetadata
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

		public System.Reflection.Metadata.BlobHandle HashValue
		{
			get
			{
				return default(System.Reflection.Metadata.BlobHandle);
			}
		}

		[NullableContext(1)]
		internal AssemblyFile(System.Reflection.Metadata.MetadataReader reader, AssemblyFileHandle handle)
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
