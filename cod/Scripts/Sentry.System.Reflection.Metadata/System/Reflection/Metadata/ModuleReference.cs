using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct ModuleReference
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private ModuleReferenceHandle Handle
		{
			get
			{
				return default(ModuleReferenceHandle);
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
		internal ModuleReference(System.Reflection.Metadata.MetadataReader reader, ModuleReferenceHandle handle)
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
