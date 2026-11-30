using Core;
using Core.Updater;
using Game.Battle.Entities.KinematicObjectsController.Models;
using Game.Battle.Entities.KinematicObjectsController.Views;
using Game.Global.SoundEmit;

namespace Game.Battle.Entities.KinematicObjectsController.Updaters
{
	public class KinematicObjectsControllerSoundUpdater : IStoppedUpdater
	{
		private readonly KinematicObjectsControllerClientModel _clientModel;

		private readonly KinematicObjectsControllerView _view;

		private readonly SoundEmitter _soundEmitter;

		private bool _soundPlayed;

		private bool _wasMoving;

		private float _wasNormalizedPosition;

		private bool? _wasIncreasing;

		public KinematicObjectsControllerSoundUpdater(KinematicObjectsControllerClientModel clientModel, KinematicObjectsControllerView view, SoundEmitter soundEmitter, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}

		private void UpdateStartMovingEvents()
		{
		}

		private void UpdateMovingEvent()
		{
		}

		private void StopMovingSound()
		{
		}

		private void UpdateEndMovingEvents()
		{
		}

		private void SetPortalState(bool isActive)
		{
		}
	}
}
