using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Locations;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.BuildingResetTime;
using Models.Models.SafeDoor;
using Models.References.Building;

namespace Game.Battle.EntityModel.SafeDoor
{
	public class SafeDoorEntityUpdater : IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		public SafeDoorEntityUpdater(SafeDoorModel safeDoorModel, LocationBuildingDescription buildingDescription, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BuildingResetTimeModel resetTimeModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable)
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
