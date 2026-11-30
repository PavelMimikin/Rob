using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct DeclarativeSecurityAttribute
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		public DeclarativeSecurityAction Action
		{
			get
			{
				return DeclarativeSecurityAction.None;
			}
		}

		public EntityHandle Parent
		{
			get
			{
				return default(EntityHandle);
			}
		}

		public System.Reflection.Metadata.BlobHandle PermissionSet
		{
			get
			{
				return default(System.Reflection.Metadata.BlobHandle);
			}
		}

		[NullableContext(1)]
		internal DeclarativeSecurityAttribute(System.Reflection.Metadata.MetadataReader reader, int rowId)
		{
			_reader = null;
			_rowId = 0;
		}
	}
}
