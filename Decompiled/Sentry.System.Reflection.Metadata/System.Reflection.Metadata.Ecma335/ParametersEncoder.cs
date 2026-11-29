namespace System.Reflection.Metadata.Ecma335;

internal readonly struct ParametersEncoder
{
	public BlobBuilder Builder { get; } = null;

	public bool HasVarArgs { get; } = false;

	public ParametersEncoder(BlobBuilder builder, bool hasVarArgs = false)
	{
	}

	public ParameterTypeEncoder AddParameter()
	{
		return default;
	}

	public ParametersEncoder StartVarArgs()
	{
		return default;
	}
}
