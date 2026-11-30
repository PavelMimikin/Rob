using Core;
using Core.Updater;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.EntityModel.Door;
using Models.Models.Door;

namespace Game.Battle.Markers.Sound.Updaters
{
	public class BreakableDoorSoundMarkerUpdater : IStoppedUpdater
	{
		private readonly BattleCameraModel _cameraModel;

		private readonly DoorModel _doorModel;

		private readonly SoundMarkersModel _soundMarkersModel;

		private readonly MarkerViewDescription _markerDescription;

		private readonly SoundMarkerDescription _soundMarkerDescription;

		private readonly DoorEntityView _doorView;

		private SoundMarkerModel _soundMarkerModel;

		private int _brokenCollidersCount;

		public BreakableDoorSoundMarkerUpdater(BattleCameraModel cameraModel, DoorModel doorModel, SoundMarkersModel soundMarkersModel, MarkerViewDescriptions markerViewDescriptions, SoundMarkerViewDescriptions soundMarkerViewDescriptions, DoorEntityView doorView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}

		private int GetBrokenCount()
		{
			return 0;
		}

		private void CreateMarker()
		{
		}

		private void RemoveMarker()
		{
		}
	}
}
