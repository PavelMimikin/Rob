using System.Collections;
using System.Collections.Generic;
using Models.Models.RegionUserSettlement;
using Models.References;
using Models.References.Location;
using Models.References.Realm;

namespace Game.Battle.Entities.Npc
{
	public class BattleNoneBuildingNpcsModel : IEnumerable<BattleNpcModel>, IEnumerable
	{
		private List<BattleNpcModel> _models;

		public BattleNoneBuildingNpcsModel(BattleModeDescription battleMode, LocationDescription locationDescription, SectorDescription sectorDescription, RegionUserSettlementModel settlementModel)
		{
		}

		public IEnumerator<BattleNpcModel> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
