using Models.Models.ClanBattle;
using Models.Models.ClanBattleClan;
using Models.Models.RegionUserClan;
using Models.References.ClanBattle;
using Models.References.Location;
using Models.References.Realm;

namespace Models.Utils.Extensions
{
	public static class ClanBattleExtension
	{
		public static LocationDescription GetClanBattleLocation(ClanConquestObjectTypeDescription clanConquestObjectType)
		{
			return null;
		}

		public static bool TryGetLocationClanBattleConquestObject(LocationDescription locationDescription, ClanBattleModel clanBattleModel, out LocationClanBattleConquestObjectDescription locationClanBattleConquestObjectDescription)
		{
			locationClanBattleConquestObjectDescription = null;
			return false;
		}

		public static LocationClanBattleConquestObjectDescription GetLocationClanBattleConquestObject(LocationDescription locationDescription, ClanBattleModel clanBattleModel)
		{
			return null;
		}

		public static ClanBattleTierDescription GetClanBattleTier(SectorDescription sector, ClanConquestObjectTypeDescription clanConquestObject)
		{
			return null;
		}

		public static ClanBattleTierDescription GetClanBattleTier(SectorDescription sector)
		{
			return null;
		}

		public static ClanBattleTierDescription GetClanBattleTier(ClanConquestObjectTypeDescription clanConquestObject)
		{
			return null;
		}

		public static bool IsInTeamClan(RegionUserClanModel clanModel, ClanBattleTeamDescription team, ClanBattleClanData defenseClan, ClanBattleClanData attackClan)
		{
			return false;
		}
	}
}
