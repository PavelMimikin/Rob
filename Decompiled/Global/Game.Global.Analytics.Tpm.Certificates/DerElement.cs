namespace Game.Global.Analytics.Tpm.Certificates;

public readonly struct DerElement
{
	public const byte SequenceTag = 48;

	public const byte BooleanTag = 1;

	public const byte BitStringTag = 3;

	public const byte OctetStringTag = 4;

	public const byte ObjectIdentifierTag = 6;

	private const int MaxLengthBytes = 3;

	public byte Tag { get; } = 0;

	public int Offset { get; } = 0;

	public int ContentOffset { get; } = 0;

	public int ContentLength { get; } = 0;

	public int End => 0;

	public int TotalLength => 0;

	private DerElement(byte tag, int offset, int contentOffset, int contentLength)
	{
	}

	public static bool TryRead(byte[] data, int offset, int limit, out DerElement element)
	{
		element = default;
		return false;
	}

	public bool ContentEquals(byte[] data, DerElement other)
	{
		return false;
	}
}
