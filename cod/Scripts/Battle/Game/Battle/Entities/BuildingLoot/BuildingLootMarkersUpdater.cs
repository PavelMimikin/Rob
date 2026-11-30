using Core;
using Core.Updater;
using Game.Battle.Markers;
using Game.Global;
using Models.Models.BuildingLoot;

namespace Game.Battle.Entities.BuildingLoot
{
	public class BuildingLootMarkersUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public BuildingLootMarkersUpdater(GlobalModel globalModel, BattleModel battleModel, BuildingLootModel model, BuildingLootView view, BuildingLootViewDescription viewDescription, MarkerViewDescriptions markerDescriptions, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
