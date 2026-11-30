using Core;
using Core.Updater;
using Game.Global;
using Game.Locations;
using Game.Targets;

namespace Game.Battle.Entities.BuyerEntity
{
	public class BattleBuyerUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public BattleBuyerUpdater(BuyerPrivateEntityModel buyerEntityModel, GlobalModel globalModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, RegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
