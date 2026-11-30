using Core;
using Core.Updater;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.BuildingLoot;

namespace Game.Battle.Entities.BuildingLoot
{
	public class BuildingLootUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly BuildingLootModel _buildingLootModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly ITargetSubsystem _targetSubsystem;

		private IUpdater _updater;

		private IRegisterDisposable _registerDisposable;

		private bool _isActive;

		public BuildingLootUpdater(GlobalModel globalModel, BattleModel battleModel, BuildingLootModel buildingLootModel, BattleScreenContent battleScreenContent, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Create()
		{
		}

		private void Dispose()
		{
		}
	}
}
