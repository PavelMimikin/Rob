namespace System.Reflection.Metadata.Ecma335;

internal readonly struct MethodSignatureEncoder
{
	public BlobBuilder Builder { get; } = null;

	public bool HasVarArgs { get; } = false;

	public MethodSignatureEncoder(BlobBuilder builder, bool hasVarArgs)
	{
	}

	public void Parameters(int parameterCount, out ReturnTypeEncoder returnType, out ParametersEncoder parameters)
	{
		returnType = default;
		parameters = default;
	}

	public void Parameters(int parameterCount, Action<ReturnTypeEncoder> returnType, Action<ParametersEncoder> parameters)
	{
	}
}
