using Core;
using Core.Updater;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.EntityModel.BreakableColliderSet;
using Models.Models.BreakableCollider;

namespace Game.Battle.Markers.Sound.Updaters
{
	public class BreakableColliderSoundMarkerUpdater : IStoppedUpdater
	{
		private readonly BattleCameraModel _cameraModel;

		private readonly BreakableColliderModel _breakableColliderModel;

		private readonly SoundMarkersModel _soundMarkersModel;

		private readonly MarkerViewDescription _markerDescription;

		private readonly SoundMarkerDescription _soundMarkerDescription;

		private readonly BreakableColliderView _view;

		private SoundMarkerModel _markerModel;

		private bool _isBroken;

		public BreakableColliderSoundMarkerUpdater(BattleCameraModel cameraModel, BreakableColliderModel breakableColliderModel, SoundMarkersModel soundMarkersModel, MarkerViewDescriptions markerViewDescriptions, SoundMarkerViewDescriptions soundMarkerViewDescriptions, BreakableColliderView view, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}

		private void CreateMarker()
		{
		}

		private void RemoveMarker()
		{
		}
	}
}
