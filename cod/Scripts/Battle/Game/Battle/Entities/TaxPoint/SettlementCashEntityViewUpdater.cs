using Core;
using Core.Updater;
using Game.Global;
using Game.Locations;
using Game.Targets;

namespace Game.Battle.Entities.TaxPoint
{
	public class SettlementCashEntityViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public SettlementCashEntityViewUpdater(SettlementCashEntityModel entity, LocationScreenViewModel locationScreenViewModel, BattleModel battleModel, BattleScreenContent content, ITargetSubsystem targetSubsystem, GlobalModel globalModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
