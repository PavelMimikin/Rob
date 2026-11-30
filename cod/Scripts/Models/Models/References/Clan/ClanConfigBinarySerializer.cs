using Framework.Core.BinaryStream;

namespace Models.References.Clan
{
	public static class ClanConfigBinarySerializer
	{
		public static void WriteClanConfig(this IBinaryWriteStream stream0, ClanConfig value)
		{
		}

		public static bool TryReadClanConfig(this IBinaryReadStream stream0, out ClanConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
