using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct LocalConstant
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private LocalConstantHandle Handle
		{
			get
			{
				return default(LocalConstantHandle);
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

		[NullableContext(1)]
		internal LocalConstant(System.Reflection.Metadata.MetadataReader reader, LocalConstantHandle handle)
		{
			_reader = null;
			_rowId = 0;
		}
	}
}
