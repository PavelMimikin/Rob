namespace System.Reflection.Metadata;

internal struct SignatureHeader : IEquatable<SignatureHeader>
{
	private readonly byte _rawValue = 0;

	public const byte CallingConventionOrKindMask = 15;

	private const byte maxCallingConvention = 5;

	public byte RawValue => 0;

	public SignatureCallingConvention CallingConvention => SignatureCallingConvention.Default;

	public SignatureKind Kind => SignatureKind.Method;

	public SignatureAttributes Attributes => SignatureAttributes.None;

	public bool HasExplicitThis => false;

	public bool IsInstance => false;

	public bool IsGeneric => false;

	public SignatureHeader(byte rawValue)
	{
	}

	public SignatureHeader(SignatureKind kind, SignatureCallingConvention convention, SignatureAttributes attributes)
	{
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(SignatureHeader other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(SignatureHeader left, SignatureHeader right)
	{
		return false;
	}

	public static bool operator !=(SignatureHeader left, SignatureHeader right)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
