namespace System.Reflection.Metadata.Ecma335;

internal readonly struct VectorEncoder
{
	public BlobBuilder Builder { get; } = null;

	public VectorEncoder(BlobBuilder builder)
	{
	}

	public LiteralsEncoder Count(int count)
	{
		return default;
	}
}
