using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.ClanBattle
{
	public static class ClanConquestObjectTypeDescriptionBinarySerializer
	{
		public static void WriteClanConquestObjectTypeDescription(this IBinaryWriteStream stream0, ClanConquestObjectTypeDescription value)
		{
		}

		public static bool TryReadClanConquestObjectTypeDescription(this IBinaryReadStream stream0, ReadOnlyEnum<ClanBattleTierDescription> ClanBattleTierDescriptionEnum, out ClanConquestObjectTypeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
