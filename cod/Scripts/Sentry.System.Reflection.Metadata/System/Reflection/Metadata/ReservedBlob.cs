using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct ReservedBlob<THandle> where THandle : struct
	{
		[CompilerGenerated]
		private readonly THandle _003CHandle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Blob _003CContent_003Ek__BackingField;

		public THandle Handle
		{
			[CompilerGenerated]
			get
			{
				return _003CHandle_003Ek__BackingField;
			}
		}

		public Blob Content
		{
			[CompilerGenerated]
			get
			{
				return _003CContent_003Ek__BackingField;
			}
		}

		internal ReservedBlob(THandle handle, Blob content)
		{
			_003CHandle_003Ek__BackingField = default(THandle);
			_003CContent_003Ek__BackingField = default(Blob);
		}

		public BlobWriter CreateWriter()
		{
			return default(BlobWriter);
		}
	}
}
