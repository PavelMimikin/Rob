using Framework.Core.BinaryStream;

namespace Models.References.Steam
{
	public static class SteamCurrencyDescriptionBinarySerializer
	{
		public static void WriteSteamCurrencyDescription(this IBinaryWriteStream stream0, SteamCurrencyDescription value)
		{
		}

		public static bool TryReadSteamCurrencyDescription(this IBinaryReadStream stream0, out SteamCurrencyDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
