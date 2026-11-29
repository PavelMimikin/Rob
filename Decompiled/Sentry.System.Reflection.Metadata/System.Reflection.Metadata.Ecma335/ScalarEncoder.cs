namespace System.Reflection.Metadata.Ecma335;

internal readonly struct ScalarEncoder
{
	public BlobBuilder Builder { get; } = null;

	public ScalarEncoder(BlobBuilder builder)
	{
	}

	public void NullArray()
	{
	}

	public void Constant(object? value)
	{
	}

	public void SystemType(string? serializedTypeName)
	{
	}

	private void String(string value)
	{
	}
}
