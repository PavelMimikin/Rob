using Framework.Core.BinaryStream;

namespace Models.References.Clan
{
	public static class ClanSearchConfigBinarySerializer
	{
		public static void WriteClanSearchConfig(this IBinaryWriteStream stream0, ClanSearchConfig value)
		{
		}

		public static bool TryReadClanSearchConfig(this IBinaryReadStream stream0, out ClanSearchConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
