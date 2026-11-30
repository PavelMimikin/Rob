using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct Document
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private System.Reflection.Metadata.DocumentHandle Handle
		{
			get
			{
				return default(System.Reflection.Metadata.DocumentHandle);
			}
		}

		public System.Reflection.Metadata.DocumentNameBlobHandle Name
		{
			get
			{
				return default(System.Reflection.Metadata.DocumentNameBlobHandle);
			}
		}

		public GuidHandle Language
		{
			get
			{
				return default(GuidHandle);
			}
		}

		public GuidHandle HashAlgorithm
		{
			get
			{
				return default(GuidHandle);
			}
		}

		public System.Reflection.Metadata.BlobHandle Hash
		{
			get
			{
				return default(System.Reflection.Metadata.BlobHandle);
			}
		}

		[NullableContext(1)]
		internal Document(System.Reflection.Metadata.MetadataReader reader, System.Reflection.Metadata.DocumentHandle handle)
		{
			_reader = null;
			_rowId = 0;
		}
	}
}
