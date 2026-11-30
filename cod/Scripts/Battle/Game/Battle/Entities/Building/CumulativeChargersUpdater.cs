using Core;
using Core.Updater;
using Game.Locations;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.BuildingModel;

namespace Game.Battle.Entities.Building
{
	public class CumulativeChargersUpdater : IStoppedUpdater
	{
		public CumulativeChargersUpdater(IBuildingModel buildingModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable, PersonalNotificationModel notificationModel, GlobalUISoundModel uiSoundModel)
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
