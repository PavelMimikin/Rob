using Core;
using Core.Updater;
using Framework.Core.Collections;
using Framework.Core.Now;
using Game.Battle.EntityModel.SafeDoor;
using Models.Models.BuildingResetTime;
using Models.Models.KinematicObjectsController;
using Models.Models.SafeDoor;

namespace Game.Battle.Entities.SafeDoor
{
	public class SafeDoorSoundUpdater : IStoppedUpdater
	{
		private readonly SafeDoorView _view;

		private readonly ReadOnly.Dictionary<int, KinematicObjectsControllerModel> _kinematicObjectsControllers;

		private readonly SafeDoorModel _safeDoorModel;

		private readonly SafeDoorViewDescription _safeDoorViewDescription;

		private readonly BuildingResetTimeModel _resetTimeModel;

		private readonly INow _now;

		private bool _isUnlocked;

		private bool _isProcessing;

		private long _lastResetTimeTs;

		public SafeDoorSoundUpdater(SafeDoorView view, BattleModel battleModel, SafeDoorModel safeDoorModel, BuildingResetTimeModel resetTimeModel, SafeDoorViewDescription safeDoorViewDescription, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}

		private void UpdateDrillProcessing(bool isDrillTakenOff)
		{
		}

		private void UpdateRoomPortal()
		{
		}
	}
}
