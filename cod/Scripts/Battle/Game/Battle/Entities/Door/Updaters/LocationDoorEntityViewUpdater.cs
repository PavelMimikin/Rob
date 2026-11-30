using Core;
using Core.Updater;
using Game.Battle.EntityModel.Door;
using Game.Common;
using Game.Global;
using Game.Targets;

namespace Game.Battle.Entities.Door.Updaters
{
	public class LocationDoorEntityViewUpdater : IStoppedUpdater
	{
		private readonly IStoppedUpdater _updater;

		public LocationDoorEntityViewUpdater(LocationDoorEntityModel entityModel, DoorEntityView doorEntityView, BattleModel battleModel, DoorViewDescription doorViewDescription, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, GlobalModel globalModel, IRegisterDisposable registerDisposable, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}
	}
}
