using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Locations;
using Models.Data;
using Models.Models.LocationPlotSpots;
using Models.Models.Settlement;

namespace Game.Battle.LocationEffects
{
	public class BattleLocationEnvironmentUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public BattleLocationEnvironmentUpdater(IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, BattleScreenView battleScreenView, LocationScreenViewModel locationScreenViewModel, LocationViewDescriptions locationViewDescriptions, IRegisterDisposable registerDisposable, ShooterData shooterData, GlobalScreenContent globalScreenContent, SettlementModel settlementModel, LocationPlotSpotsModel locationPlotSpotsModel, string roomId)
		{
		}

		public void Update()
		{
		}
	}
}
