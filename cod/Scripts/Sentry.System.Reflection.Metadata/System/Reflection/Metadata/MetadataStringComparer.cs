using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct MetadataStringComparer
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		internal MetadataStringComparer(System.Reflection.Metadata.MetadataReader reader)
		{
			_reader = null;
		}

		public bool Equals(StringHandle handle, string value)
		{
			return false;
		}

		public bool Equals(StringHandle handle, string value, bool ignoreCase)
		{
			return false;
		}

		public bool Equals(NamespaceDefinitionHandle handle, string value)
		{
			return false;
		}

		public bool Equals(NamespaceDefinitionHandle handle, string value, bool ignoreCase)
		{
			return false;
		}

		public bool Equals(System.Reflection.Metadata.DocumentNameBlobHandle handle, string value)
		{
			return false;
		}

		public bool Equals(System.Reflection.Metadata.DocumentNameBlobHandle handle, string value, bool ignoreCase)
		{
			return false;
		}

		public bool StartsWith(StringHandle handle, string value)
		{
			return false;
		}

		public bool StartsWith(StringHandle handle, string value, bool ignoreCase)
		{
			return false;
		}
	}
}
