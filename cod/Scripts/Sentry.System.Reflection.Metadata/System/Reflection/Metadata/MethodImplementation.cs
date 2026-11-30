using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct MethodImplementation
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private MethodImplementationHandle Handle
		{
			get
			{
				return default(MethodImplementationHandle);
			}
		}

		public TypeDefinitionHandle Type
		{
			get
			{
				return default(TypeDefinitionHandle);
			}
		}

		public EntityHandle MethodBody
		{
			get
			{
				return default(EntityHandle);
			}
		}

		public EntityHandle MethodDeclaration
		{
			get
			{
				return default(EntityHandle);
			}
		}

		[NullableContext(1)]
		internal MethodImplementation(System.Reflection.Metadata.MetadataReader reader, MethodImplementationHandle handle)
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
