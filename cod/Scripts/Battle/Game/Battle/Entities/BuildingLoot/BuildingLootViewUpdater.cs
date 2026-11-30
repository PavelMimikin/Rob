using Core;
using Core.Updater;
using Game.Global;
using Game.Targets;
using Models.Models.BuildingLoot;

namespace Game.Battle.Entities.BuildingLoot
{
	public class BuildingLootViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public BuildingLootViewUpdater(GlobalModel globalModel, BattleModel battleModel, BuildingLootModel model, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
