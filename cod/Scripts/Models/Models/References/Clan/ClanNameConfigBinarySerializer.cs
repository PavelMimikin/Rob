using Framework.Core.BinaryStream;

namespace Models.References.Clan
{
	public static class ClanNameConfigBinarySerializer
	{
		public static void WriteClanNameConfig(this IBinaryWriteStream stream0, ClanNameConfig value)
		{
		}

		public static bool TryReadClanNameConfig(this IBinaryReadStream stream0, out ClanNameConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
