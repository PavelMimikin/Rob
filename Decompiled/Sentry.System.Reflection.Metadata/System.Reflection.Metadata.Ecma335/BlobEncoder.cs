namespace System.Reflection.Metadata.Ecma335;

internal readonly struct BlobEncoder
{
	public BlobBuilder Builder { get; } = null;

	public BlobEncoder(BlobBuilder builder)
	{
	}

	public SignatureTypeEncoder FieldSignature()
	{
		return default;
	}

	public GenericTypeArgumentsEncoder MethodSpecificationSignature(int genericArgumentCount)
	{
		return default;
	}

	public MethodSignatureEncoder MethodSignature(SignatureCallingConvention convention = SignatureCallingConvention.Default, int genericParameterCount = 0, bool isInstanceMethod = false)
	{
		return default;
	}

	public MethodSignatureEncoder PropertySignature(bool isInstanceProperty = false)
	{
		return default;
	}

	public void CustomAttributeSignature(out FixedArgumentsEncoder fixedArguments, out CustomAttributeNamedArgumentsEncoder namedArguments)
	{
		fixedArguments = default;
		namedArguments = default;
	}

	public void CustomAttributeSignature(Action<FixedArgumentsEncoder> fixedArguments, Action<CustomAttributeNamedArgumentsEncoder> namedArguments)
	{
	}

	public LocalVariablesEncoder LocalVariableSignature(int variableCount)
	{
		return default;
	}

	public SignatureTypeEncoder TypeSpecificationSignature()
	{
		return default;
	}

	public PermissionSetEncoder PermissionSetBlob(int attributeCount)
	{
		return default;
	}

	public NamedArgumentsEncoder PermissionSetArguments(int argumentCount)
	{
		return default;
	}
}
