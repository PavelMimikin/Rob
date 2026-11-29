namespace System.Reflection.Metadata.Ecma335;

internal readonly struct LiteralsEncoder
{
	public BlobBuilder Builder { get; } = null;

	public LiteralsEncoder(BlobBuilder builder)
	{
	}

	public LiteralEncoder AddLiteral()
	{
		return default;
	}
}
