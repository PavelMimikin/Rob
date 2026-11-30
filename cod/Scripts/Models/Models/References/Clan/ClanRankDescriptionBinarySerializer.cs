using Framework.Core.BinaryStream;

namespace Models.References.Clan
{
	public static class ClanRankDescriptionBinarySerializer
	{
		public static void WriteClanRankDescription(this IBinaryWriteStream stream0, ClanRankDescription value)
		{
		}

		public static bool TryReadClanRankDescription(this IBinaryReadStream stream0, out ClanRankDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
