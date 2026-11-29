namespace System.Reflection.Metadata.Ecma335;

internal readonly struct GenericTypeArgumentsEncoder
{
	public BlobBuilder Builder { get; } = null;

	public GenericTypeArgumentsEncoder(BlobBuilder builder)
	{
	}

	public SignatureTypeEncoder AddArgument()
	{
		return default;
	}
}
