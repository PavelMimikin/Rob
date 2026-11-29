namespace System.Reflection.Metadata.Ecma335;

internal readonly struct ParameterTypeEncoder
{
	public BlobBuilder Builder { get; } = null;

	public ParameterTypeEncoder(BlobBuilder builder)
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
}
