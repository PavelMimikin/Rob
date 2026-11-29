namespace System.Reflection.Metadata.Ecma335;

internal readonly struct CustomAttributeArrayTypeEncoder
{
	public BlobBuilder Builder { get; } = null;

	public CustomAttributeArrayTypeEncoder(BlobBuilder builder)
	{
	}

	public void ObjectArray()
	{
	}

	public CustomAttributeElementTypeEncoder ElementType()
	{
		return default;
	}
}
