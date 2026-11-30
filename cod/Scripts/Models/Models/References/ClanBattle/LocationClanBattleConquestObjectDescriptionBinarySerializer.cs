using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.ClanBattle
{
	public static class LocationClanBattleConquestObjectDescriptionBinarySerializer
	{
		public static void WriteLocationClanBattleConquestObjectDescription(this IBinaryWriteStream stream0, LocationClanBattleConquestObjectDescription value)
		{
		}

		public static bool TryReadLocationClanBattleConquestObjectDescription(this IBinaryReadStream stream0, ReadOnlyEnum<ClanConquestObjectTypeDescription> ClanConquestObjectTypeDescriptionEnum, out LocationClanBattleConquestObjectDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
