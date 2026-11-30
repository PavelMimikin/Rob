using System.Collections.Generic;
using Models.Models.Realm;
using Models.Models.SettlementHelperModel;
using Models.References;
using Models.References.Realm;
using Models.References.SettlementBuilding;

namespace Models.Models.SettlementBonus
{
	public class SettlementBonusModel
	{
		private readonly SectorDescription _sector;

		private readonly SettlementDescription _settlement;

		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly RealmVersion _realmVersion;

		public SettlementBonusModel(SectorDescription sector, SettlementDescription settlement, ISettlementHelperModel settlementHelperModel, RealmVersion realmVersion)
		{
		}

		public bool TryGetSettlerBonus(long publicId, out IReadOnlyList<SettlementBuildingBonusDescription> bonuses)
		{
			bonuses = null;
			return false;
		}

		public bool TryGetBonus(out IReadOnlyList<SettlementBuildingBonusDescription> bonuses)
		{
			bonuses = null;
			return false;
		}
	}
}
