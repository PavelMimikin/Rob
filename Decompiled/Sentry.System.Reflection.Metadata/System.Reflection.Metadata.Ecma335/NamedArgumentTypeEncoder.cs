namespace System.Reflection.Metadata.Ecma335;

internal readonly struct NamedArgumentTypeEncoder
{
	public BlobBuilder Builder { get; } = null;

	public NamedArgumentTypeEncoder(BlobBuilder builder)
	{
	}

	public CustomAttributeElementTypeEncoder ScalarType()
	{
		return default;
	}

	public void Object()
	{
	}

	public CustomAttributeArrayTypeEncoder SZArray()
	{
		return default;
	}
}
