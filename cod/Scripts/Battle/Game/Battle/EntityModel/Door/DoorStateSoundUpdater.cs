using Core.Updater;
using Game.Global.SoundEmit;
using Models.Models.Door;
using Models.References.Door;
using UnityEngine;

namespace Game.Battle.EntityModel.Door
{
	public class DoorStateSoundUpdater : IStoppedUpdater
	{
		private readonly DoorModel _serverModel;

		private readonly DoorEntityView _view;

		private readonly Vector3 _viewForward;

		private readonly Vector3 _portalCenter;

		private readonly DoorViewDescription _doorViewDescription;

		private readonly SoundEmitter _soundEmitter;

		private readonly bool _hasSoundPortal;

		private DoorStateDescription _doorState;

		private bool _isSoundPortalOpened;

		public DoorStateSoundUpdater(DoorModel serverModel, DoorEntityView view, DoorViewDescription doorViewDescription, SoundEmitter soundEmitter)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}

		private void UpdateDoorState()
		{
		}

		private void UpdateSoundPortalState()
		{
		}

		private bool GetIsBreakableColliderSetBroken()
		{
			return false;
		}
	}
}
