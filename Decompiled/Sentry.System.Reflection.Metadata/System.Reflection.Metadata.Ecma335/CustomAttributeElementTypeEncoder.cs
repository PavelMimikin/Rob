namespace System.Reflection.Metadata.Ecma335;

internal readonly struct CustomAttributeElementTypeEncoder
{
	public BlobBuilder Builder { get; } = null;

	public CustomAttributeElementTypeEncoder(BlobBuilder builder)
	{
	}

	private void WriteTypeCode(SerializationTypeCode value)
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

	public void PrimitiveType(PrimitiveSerializationTypeCode type)
	{
	}

	public void SystemType()
	{
	}

	public void Enum(string enumTypeName)
	{
	}
}
