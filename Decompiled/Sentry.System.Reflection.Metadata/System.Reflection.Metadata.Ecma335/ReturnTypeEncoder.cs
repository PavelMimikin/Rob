namespace System.Reflection.Metadata.Ecma335;

internal readonly struct ReturnTypeEncoder
{
	public BlobBuilder Builder { get; } = null;

	public ReturnTypeEncoder(BlobBuilder builder)
	{
	}

	public CustomModifiersEncoder CustomModifiers()
	{
		return default;
	}

	public SignatureTypeEncoder Type(bool isByRef = false)
	{
		return default;
	}

	public void TypedReference()
	{
	}

	public void Void()
	{
	}
}
