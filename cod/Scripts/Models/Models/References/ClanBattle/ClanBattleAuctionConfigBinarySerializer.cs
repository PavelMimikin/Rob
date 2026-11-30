using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Realm;

namespace Models.References.ClanBattle
{
	public static class ClanBattleAuctionConfigBinarySerializer
	{
		public static void WriteClanBattleAuctionConfig(this IBinaryWriteStream stream0, ClanBattleAuctionConfig value)
		{
		}

		public static bool TryReadClanBattleAuctionConfig(this IBinaryReadStream stream0, ReadOnlyEnum<TierDescription> TierDescriptionEnum, out ClanBattleAuctionConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
