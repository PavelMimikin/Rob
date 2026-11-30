using Framework.Core.BinaryStream;

namespace Models.References.Clan
{
	public static class ClanTagConfigBinarySerializer
	{
		public static void WriteClanTagConfig(this IBinaryWriteStream stream0, ClanTagConfig value)
		{
		}

		public static bool TryReadClanTagConfig(this IBinaryReadStream stream0, out ClanTagConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
