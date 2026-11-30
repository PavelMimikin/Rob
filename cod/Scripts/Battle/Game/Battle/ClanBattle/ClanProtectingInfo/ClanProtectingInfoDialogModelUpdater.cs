using Core.Updater;
using Framework.Core.Now;
using Game.Global;
using Game.Global.Clan.Model;
using Models.References.ClanBattle;

namespace Game.Battle.ClanBattle.ClanProtectingInfo
{
	public class ClanProtectingInfoDialogModelUpdater : IUpdater
	{
		private readonly ClanProtectingInfoDialogModel _model;

		private readonly INow _now;

		private readonly ClanModel _clanModel;

		private readonly IRealmInfoSourceModel _realmInfoSourceModel;

		private readonly ClanBattleBetModel _clanBattleBetModel;

		private readonly ClanBattleAuctionPeriodConfig _auctionPeriodConfig;

		public ClanProtectingInfoDialogModelUpdater(ClanProtectingInfoDialogModel model, IRealmInfoSourceModel realmInfoSourceModel, INow now, ClanModel clanModel)
		{
		}

		public void Update()
		{
		}
	}
}
