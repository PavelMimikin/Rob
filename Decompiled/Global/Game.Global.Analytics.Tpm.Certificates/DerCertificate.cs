namespace Game.Global.Analytics.Tpm.Certificates;

public readonly struct DerCertificate
{
	private const byte VersionTag = 160;

	private const byte IntegerTag = 2;

	private const byte ExtensionsTag = 163;

	private const byte KeyCertSignBit = 4;

	private static readonly byte[] _basicConstraintsOid;

	private static readonly byte[] _keyUsageOid;

	public bool IsCertificateAuthority { get; } = false;

	public bool IsSelfIssued { get; } = false;

	private DerCertificate(bool isCertificateAuthority, bool isSelfIssued)
	{
	}

	public static bool IsWellFormed(byte[] data, int offset, int limit, out int length)
	{
		length = default;
		return false;
	}

	public static bool TryParse(byte[] der, out DerCertificate certificate)
	{
		certificate = default;
		return false;
	}

	private static bool TryReadSequence(byte[] data, int offset, int limit, out DerElement element)
	{
		element = default;
		return false;
	}

	private static bool TryReadIsCertificateAuthority(byte[] der, DerElement extensionsWrapper, out bool isCertificateAuthority)
	{
		isCertificateAuthority = default;
		return false;
	}

	private static bool TryReadExtensionValue(byte[] der, int offset, int limit, out DerElement value)
	{
		value = default;
		return false;
	}

	private static bool IsOid(byte[] der, DerElement oid, byte[] expected)
	{
		return false;
	}

	private static bool HasCertificateAuthorityFlag(byte[] der, DerElement value)
	{
		return false;
	}

	private static bool HasKeyCertSignUsage(byte[] der, DerElement value)
	{
		return false;
	}
}
