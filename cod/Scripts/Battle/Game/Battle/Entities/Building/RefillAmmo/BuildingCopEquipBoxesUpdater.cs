using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Locations;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.CopEquipBoxes;
using Models.References.Building;

namespace Game.Battle.Entities.Building.RefillAmmo
{
	public class BuildingCopEquipBoxesUpdater : IStoppedUpdater
	{
		private readonly List<IStoppedUpdater> _updaters;

		public BuildingCopEquipBoxesUpdater(LocationBuildingDescription locationBuildingDescription, CopEquipBoxesModel copEquipBoxesModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, PersonalNotificationModel notificationModel, GlobalUISoundModel uiSoundModel, ITargetSubsystem targetSubsystem, BattleScreenContent content, IRegisterDisposable registerDisposable)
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
