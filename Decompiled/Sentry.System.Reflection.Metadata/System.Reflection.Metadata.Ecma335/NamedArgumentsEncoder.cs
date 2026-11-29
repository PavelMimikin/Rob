namespace System.Reflection.Metadata.Ecma335;

internal readonly struct NamedArgumentsEncoder
{
	public BlobBuilder Builder { get; } = null;

	public NamedArgumentsEncoder(BlobBuilder builder)
	{
	}

	public void AddArgument(bool isField, out NamedArgumentTypeEncoder type, out NameEncoder name, out LiteralEncoder literal)
	{
		type = default;
		name = default;
		literal = default;
	}

	public void AddArgument(bool isField, Action<NamedArgumentTypeEncoder> type, Action<NameEncoder> name, Action<LiteralEncoder> literal)
	{
	}
}
