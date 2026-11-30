using Core.Updater;
using Framework.Core.Now;
using Models.Models.PublicId;
using Models.Models.Settlement;
using Models.Models.SettlementCash;

namespace Game.Battle.Taxes.Settlement
{
	public class TaxCollectionSettlementModelUpdater : IUpdater
	{
		private readonly SettlementModel _settlementModel;

		private readonly SettlementCashModel _settlementCashModel;

		private readonly TaxCollectionSettlementModel _taxSettlementModel;

		private readonly PublicIdModel _publicIdModel;

		private readonly INow _now;

		public TaxCollectionSettlementModelUpdater(BattleModel battleModel, PublicIdModel publicIdModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
