using Framework.Core.BinaryStream;

namespace Models.Replication.NetworkPacketHeader
{
	public static class BattleNetworkPacketExtensions
	{
		public static void WriteBattleNetworkPacketType(this IBinaryWriteStream stream, BattleNetworkPacketType battleNetworkPacketType)
		{
		}

		public static bool TryReadBattleNetworkPacketType(this IBinaryReadStream stream, out BattleNetworkPacketType battleNetworkPacketType)
		{
			battleNetworkPacketType = default(BattleNetworkPacketType);
			return false;
		}
	}
}
