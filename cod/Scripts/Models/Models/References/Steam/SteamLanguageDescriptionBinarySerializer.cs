using Framework.Core.BinaryStream;

namespace Models.References.Steam
{
	public static class SteamLanguageDescriptionBinarySerializer
	{
		public static void WriteSteamLanguageDescription(this IBinaryWriteStream stream0, SteamLanguageDescription value)
		{
		}

		public static bool TryReadSteamLanguageDescription(this IBinaryReadStream stream0, out SteamLanguageDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
