using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct LocalVariable
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private LocalVariableHandle Handle
		{
			get
			{
				return default(LocalVariableHandle);
			}
		}

		public LocalVariableAttributes Attributes
		{
			get
			{
				return LocalVariableAttributes.None;
			}
		}

		public int Index
		{
			get
			{
				return 0;
			}
		}

		public StringHandle Name
		{
			get
			{
				return default(StringHandle);
			}
		}

		[NullableContext(1)]
		internal LocalVariable(System.Reflection.Metadata.MetadataReader reader, LocalVariableHandle handle)
		{
			_reader = null;
			_rowId = 0;
		}
	}
}
