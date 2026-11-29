namespace System.Reflection.Metadata.Ecma335;

internal readonly struct FixedArgumentsEncoder
{
	public BlobBuilder Builder { get; } = null;

	public FixedArgumentsEncoder(BlobBuilder builder)
	{
	}

	public LiteralEncoder AddArgument()
	{
		return default;
	}
}
