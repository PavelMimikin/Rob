using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct ImportScope
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private ImportScopeHandle Handle
		{
			get
			{
				return default(ImportScopeHandle);
			}
		}

		public ImportScopeHandle Parent
		{
			get
			{
				return default(ImportScopeHandle);
			}
		}

		public System.Reflection.Metadata.BlobHandle ImportsBlob
		{
			get
			{
				return default(System.Reflection.Metadata.BlobHandle);
			}
		}

		[NullableContext(1)]
		internal ImportScope(System.Reflection.Metadata.MetadataReader reader, ImportScopeHandle handle)
		{
			_reader = null;
			_rowId = 0;
		}

		public ImportDefinitionCollection GetImports()
		{
			return default(ImportDefinitionCollection);
		}
	}
}
