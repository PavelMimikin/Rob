using Core;
using Core.Updater;
using Game.Locations;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.CopEquipBox;

namespace Game.Battle.Entities.Building.RefillAmmo
{
	public class BuildingRefillAmmoUpdater : IStoppedUpdater
	{
		private readonly IStoppedUpdater _updater;

		public BuildingRefillAmmoUpdater(BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, CopEquipBoxModel copEquipBoxModel, PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable)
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
