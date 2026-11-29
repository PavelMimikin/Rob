namespace System.Reflection.Metadata.Ecma335;

internal readonly struct SignatureTypeEncoder
{
	public BlobBuilder Builder { get; } = null;

	public SignatureTypeEncoder(BlobBuilder builder)
	{
	}

	private void WriteTypeCode(SignatureTypeCode value)
	{
	}

	private void ClassOrValue(bool isValueType)
	{
	}

	public void Boolean()
	{
	}

	public void Char()
	{
	}

	public void SByte()
	{
	}

	public void Byte()
	{
	}

	public void Int16()
	{
	}

	public void UInt16()
	{
	}

	public void Int32()
	{
	}

	public void UInt32()
	{
	}

	public void Int64()
	{
	}

	public void UInt64()
	{
	}

	public void Single()
	{
	}

	public void Double()
	{
	}

	public void String()
	{
	}

	public void IntPtr()
	{
	}

	public void UIntPtr()
	{
	}

	public void Object()
	{
	}

	public void PrimitiveType(PrimitiveTypeCode type)
	{
	}

	public void Array(out SignatureTypeEncoder elementType, out ArrayShapeEncoder arrayShape)
	{
		elementType = default;
		arrayShape = default;
	}

	public void Array(Action<SignatureTypeEncoder> elementType, Action<ArrayShapeEncoder> arrayShape)
	{
	}

	public void Type(EntityHandle type, bool isValueType)
	{
	}

	public MethodSignatureEncoder FunctionPointer(SignatureCallingConvention convention = SignatureCallingConvention.Default, FunctionPointerAttributes attributes = FunctionPointerAttributes.None, int genericParameterCount = 0)
	{
		return default;
	}

	public GenericTypeArgumentsEncoder GenericInstantiation(EntityHandle genericType, int genericArgumentCount, bool isValueType)
	{
		return default;
	}

	public void GenericMethodTypeParameter(int parameterIndex)
	{
	}

	public void GenericTypeParameter(int parameterIndex)
	{
	}

	public SignatureTypeEncoder Pointer()
	{
		return default;
	}

	public void VoidPointer()
	{
	}

	public SignatureTypeEncoder SZArray()
	{
		return default;
	}

	public CustomModifiersEncoder CustomModifiers()
	{
		return default;
	}
}
