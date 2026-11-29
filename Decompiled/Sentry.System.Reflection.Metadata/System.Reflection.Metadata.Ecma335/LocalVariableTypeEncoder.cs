namespace System.Reflection.Metadata.Ecma335;

internal readonly struct LocalVariableTypeEncoder
{
	public BlobBuilder Builder { get; } = null;

	public LocalVariableTypeEncoder(BlobBuilder builder)
	{
	}

	public CustomModifiersEncoder CustomModifiers()
	{
		return default;
	}

	public SignatureTypeEncoder Type(bool isByRef = false, bool isPinned = false)
	{
		return default;
	}

	public void TypedReference()
	{
	}
}
