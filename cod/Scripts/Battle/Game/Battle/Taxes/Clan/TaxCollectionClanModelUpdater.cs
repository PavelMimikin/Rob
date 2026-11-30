using Core.Updater;
using Framework.Core.Now;
using Game.Global;
using Game.Global.Clan.Model;
using Models.Models.Settlement;

namespace Game.Battle.Taxes.Clan
{
	public class TaxCollectionClanModelUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly SettlementModel _settlementModel;

		private readonly TaxCollectionClanModel _taxClanModel;

		private readonly INow _now;

		public TaxCollectionClanModelUpdater(GlobalModel globalModel, BattleModel battleModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
