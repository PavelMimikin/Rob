namespace System.Reflection.Metadata.Ecma335;

internal readonly struct CustomAttributeNamedArgumentsEncoder
{
	public BlobBuilder Builder { get; } = null;

	public CustomAttributeNamedArgumentsEncoder(BlobBuilder builder)
	{
	}

	public NamedArgumentsEncoder Count(int count)
	{
		return default;
	}
}
