using System.Runtime.CompilerServices;

namespace Game.Global.Analytics.Tpm.Certificates
{
	[IsReadOnly]
	public struct DerCertificate
	{
		private const byte VersionTag = 160;

		private const byte IntegerTag = 2;

		private const byte ExtensionsTag = 163;

		private const byte KeyCertSignBit = 4;

		private static readonly byte[] _basicConstraintsOid;

		private static readonly byte[] _keyUsageOid;

		[CompilerGenerated]
		private readonly bool _003CIsCertificateAuthority_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsSelfIssued_003Ek__BackingField;

		public bool IsCertificateAuthority
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCertificateAuthority_003Ek__BackingField;
			}
		}

		public bool IsSelfIssued
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSelfIssued_003Ek__BackingField;
			}
		}

		private DerCertificate(bool isCertificateAuthority, bool isSelfIssued)
		{
			_003CIsCertificateAuthority_003Ek__BackingField = false;
			_003CIsSelfIssued_003Ek__BackingField = false;
		}

		public static bool IsWellFormed(byte[] data, int offset, int limit, out int length)
		{
			length = default(int);
			return false;
		}

		public static bool TryParse(byte[] der, out DerCertificate certificate)
		{
			certificate = default(DerCertificate);
			return false;
		}

		private static bool TryReadSequence(byte[] data, int offset, int limit, out DerElement element)
		{
			element = default(DerElement);
			return false;
		}

		private static bool TryReadIsCertificateAuthority(byte[] der, DerElement extensionsWrapper, out bool isCertificateAuthority)
		{
			isCertificateAuthority = default(bool);
			return false;
		}

		private static bool TryReadExtensionValue(byte[] der, int offset, int limit, out DerElement value)
		{
			value = default(DerElement);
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
}
