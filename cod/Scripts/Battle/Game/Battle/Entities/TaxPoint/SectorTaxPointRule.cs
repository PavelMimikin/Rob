using Framework.Core.Now;
using Game.Global.Clan.Model;
using Models.Models.Settlement;

namespace Game.Battle.Entities.TaxPoint
{
	public static class SectorTaxPointRule
	{
		public static bool CanShowSectorTaxPointMarker(long publicId, ClanModel clanModel, SettlementModel settlementModel, INow now)
		{
			return false;
		}
	}
}
