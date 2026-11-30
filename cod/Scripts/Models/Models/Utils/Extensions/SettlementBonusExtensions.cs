using System.Collections.Generic;
using Models.Models.Realm;
using Models.References;
using Models.References.Realm;
using Models.References.SettlementBuilding;

namespace Models.Utils.Extensions
{
	public static class SettlementBonusExtensions
	{
		public static bool TryGetSettlementBonuses(SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion, out IReadOnlyList<SettlementBuildingBonusDescription> settlementBonuses)
		{
			settlementBonuses = null;
			return false;
		}

		public static bool TryGetSettlementDefensePointsBonus(SectorDescription sector, SettlementDescription settlement, RealmVersion realmVersion, out SettlementBuildingDefensePointsBonusDescription defensePointsBonus)
		{
			defensePointsBonus = null;
			return false;
		}
	}
}
