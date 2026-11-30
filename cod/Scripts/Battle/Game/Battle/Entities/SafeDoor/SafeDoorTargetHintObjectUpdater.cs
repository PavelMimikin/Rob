using Core;
using Core.Updater;
using Framework.Core.Collections;
using Game.Battle.EntityModel.SafeDoor;
using Game.Battle.TargetHint;
using Game.Targets;
using Models.Models.KinematicObjectsController;
using Models.Models.SafeDoor;

namespace Game.Battle.Entities.SafeDoor
{
	public class SafeDoorTargetHintObjectUpdater : IStoppedUpdater
	{
		private readonly SafeDoorView _view;

		private readonly ITargetObject _targetObject;

		private readonly SafeDoorModel _safeDoorModel;

		private readonly TargetHintObjectsModel _targetHintObjectsModel;

		private readonly ReadOnly.Dictionary<int, KinematicObjectsControllerModel> _kinematicObjectsControllers;

		private bool _isHintActive;

		public SafeDoorTargetHintObjectUpdater(SafeDoorView view, ITargetObject targetObject, BattleModel battleModel, SafeDoorModel safeDoorModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateHintActive(bool isHintActive)
		{
		}

		public void Stop()
		{
		}
	}
}
