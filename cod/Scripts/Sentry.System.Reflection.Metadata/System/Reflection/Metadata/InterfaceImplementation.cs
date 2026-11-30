using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct InterfaceImplementation
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private InterfaceImplementationHandle Handle
		{
			get
			{
				return default(InterfaceImplementationHandle);
			}
		}

		public EntityHandle Interface
		{
			get
			{
				return default(EntityHandle);
			}
		}

		[NullableContext(1)]
		internal InterfaceImplementation(System.Reflection.Metadata.MetadataReader reader, InterfaceImplementationHandle handle)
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
