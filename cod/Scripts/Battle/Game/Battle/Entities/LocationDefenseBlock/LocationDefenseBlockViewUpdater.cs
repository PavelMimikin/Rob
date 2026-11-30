using Core;
using Core.Updater;
using Game.Battle.Entities.DefenseBlock;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;

namespace Game.Battle.Entities.LocationDefenseBlock
{
	public class LocationDefenseBlockViewUpdater : IUpdater
	{
		private readonly IUpdater[] _updaters;

		public LocationDefenseBlockViewUpdater(DefenseBlockModel defenseBlockModel, LocationDefenseBlockEntityModel entityModel, GlobalModel globalModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
