namespace System.Reflection.Metadata.Ecma335;

internal readonly struct LocalVariablesEncoder
{
	public BlobBuilder Builder { get; } = null;

	public LocalVariablesEncoder(BlobBuilder builder)
	{
	}

	public LocalVariableTypeEncoder AddVariable()
	{
		return default;
	}
}
