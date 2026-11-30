using Core;
using Core.Updater;
using Framework.Core.Collections;
using Models.Models.KinematicObjectsController;
using Models.Models.SafeDoor;

namespace Game.Battle.EntityModel.SafeDoor
{
	public class SafeDoorAnimationUpdater : IStoppedUpdater
	{
		private const float _toSeconds = 0.001f;

		private readonly ReadOnly.Dictionary<int, KinematicObjectsControllerModel> _kinematicObjectsControllers;

		private readonly SafeDoorModel _safeDoorModel;

		private readonly SafeDoorView _view;

		private bool _isUnlocked;

		public SafeDoorAnimationUpdater(ReadOnly.Dictionary<int, KinematicObjectsControllerModel> kinematicObjectsControllers, SafeDoorModel safeDoorModel, SafeDoorView view, IRegisterDisposable registerDisposable)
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
