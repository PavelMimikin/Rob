namespace System.Reflection.Metadata;

internal readonly struct MetadataStringComparer
{
	private readonly MetadataReader _reader = null;

	internal MetadataStringComparer(MetadataReader reader)
	{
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

	public bool Equals(DocumentNameBlobHandle handle, string value)
	{
		return false;
	}

	public bool Equals(DocumentNameBlobHandle handle, string value, bool ignoreCase)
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
