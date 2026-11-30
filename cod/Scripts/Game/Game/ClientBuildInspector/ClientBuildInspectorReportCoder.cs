using System.Security.Cryptography;

namespace Game.ClientBuildInspector
{
	public static class ClientBuildInspectorReportCoder
	{
		public const int AesKeySize = 32;

		public const int HmacKeySize = 32;

		public const int IvSize = 16;

		public const int HmacSize = 32;

		public static readonly byte[] Magic;

		public static byte[] Encrypt(byte[] data, string publicKeyXml)
		{
			return null;
		}

		public static Aes CreateAes(byte[] keys)
		{
			return null;
		}

		public static byte[] ComputeHmac(byte[] keys, byte[] data, int length)
		{
			return null;
		}

		private static byte[] SubArray(byte[] source, int offset, int length)
		{
			return null;
		}
	}
}
