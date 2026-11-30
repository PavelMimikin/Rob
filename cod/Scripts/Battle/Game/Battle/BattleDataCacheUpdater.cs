using ClientCore.Utils;
using Core;
using Core.Updater;
using Game.Global;
using Models.Models.GatherSettlementCollections;

namespace Game.Battle
{
	public class BattleDataCacheUpdater : IUpdater
	{
		private readonly IClientUpdater _characterSlotsUpdater;

		private readonly IUpdater _clanBattleTeamCacheUpdater;

		private readonly GatherSettlementCollectionsModel _gatherSettlementCollectionsModel;

		public BattleDataCacheUpdater(BattleModel battleModel, GlobalModel globalModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
