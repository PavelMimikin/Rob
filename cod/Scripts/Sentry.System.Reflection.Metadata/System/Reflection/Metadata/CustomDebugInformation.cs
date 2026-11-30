using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct CustomDebugInformation
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private CustomDebugInformationHandle Handle
		{
			get
			{
				return default(CustomDebugInformationHandle);
			}
		}

		public EntityHandle Parent
		{
			get
			{
				return default(EntityHandle);
			}
		}

		public GuidHandle Kind
		{
			get
			{
				return default(GuidHandle);
			}
		}

		public System.Reflection.Metadata.BlobHandle Value
		{
			get
			{
				return default(System.Reflection.Metadata.BlobHandle);
			}
		}

		[NullableContext(1)]
		internal CustomDebugInformation(System.Reflection.Metadata.MetadataReader reader, CustomDebugInformationHandle handle)
		{
			_reader = null;
			_rowId = 0;
		}
	}
}
