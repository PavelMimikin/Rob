using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct LocalScope
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private LocalScopeHandle Handle
		{
			get
			{
				return default(LocalScopeHandle);
			}
		}

		public System.Reflection.Metadata.MethodDefinitionHandle Method
		{
			get
			{
				return default(System.Reflection.Metadata.MethodDefinitionHandle);
			}
		}

		public ImportScopeHandle ImportScope
		{
			get
			{
				return default(ImportScopeHandle);
			}
		}

		public int StartOffset
		{
			get
			{
				return 0;
			}
		}

		public int Length
		{
			get
			{
				return 0;
			}
		}

		public int EndOffset
		{
			get
			{
				return 0;
			}
		}

		[NullableContext(1)]
		internal LocalScope(System.Reflection.Metadata.MetadataReader reader, LocalScopeHandle handle)
		{
			_reader = null;
			_rowId = 0;
		}

		public LocalVariableHandleCollection GetLocalVariables()
		{
			return default(LocalVariableHandleCollection);
		}

		public LocalConstantHandleCollection GetLocalConstants()
		{
			return default(LocalConstantHandleCollection);
		}

		public LocalScopeHandleCollection.ChildrenEnumerator GetChildren()
		{
			return default(LocalScopeHandleCollection.ChildrenEnumerator);
		}
	}
}
