using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct Constant
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private ConstantHandle Handle
		{
			get
			{
				return default(ConstantHandle);
			}
		}

		public ConstantTypeCode TypeCode
		{
			get
			{
				return ConstantTypeCode.Invalid;
			}
		}

		public System.Reflection.Metadata.BlobHandle Value
		{
			get
			{
				return default(System.Reflection.Metadata.BlobHandle);
			}
		}

		public EntityHandle Parent
		{
			get
			{
				return default(EntityHandle);
			}
		}

		[NullableContext(1)]
		internal Constant(System.Reflection.Metadata.MetadataReader reader, int rowId)
		{
			_reader = null;
			_rowId = 0;
		}
	}
}
