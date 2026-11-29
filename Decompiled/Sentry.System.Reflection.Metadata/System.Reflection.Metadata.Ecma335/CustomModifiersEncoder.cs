namespace System.Reflection.Metadata.Ecma335;

internal readonly struct CustomModifiersEncoder
{
	public BlobBuilder Builder { get; } = null;

	public CustomModifiersEncoder(BlobBuilder builder)
	{
	}

	public CustomModifiersEncoder AddModifier(EntityHandle type, bool isOptional)
	{
		return default;
	}
}
