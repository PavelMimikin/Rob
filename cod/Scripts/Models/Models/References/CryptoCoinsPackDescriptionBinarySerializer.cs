using Framework.Core.BinaryStream;

namespace Models.References
{
	public static class CryptoCoinsPackDescriptionBinarySerializer
	{
		public static void WriteCryptoCoinsPackDescription(this IBinaryWriteStream stream0, CryptoCoinsPackDescription value)
		{
		}

		public static bool TryReadCryptoCoinsPackDescription(this IBinaryReadStream stream0, out CryptoCoinsPackDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
