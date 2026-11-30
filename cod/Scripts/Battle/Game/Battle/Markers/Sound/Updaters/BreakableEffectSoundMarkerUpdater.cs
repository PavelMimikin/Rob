using Core;
using Core.Updater;
using Game.Battle.Entities.BreakableEffect.Models;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.EntityModel.BreakableColliderSet;

namespace Game.Battle.Markers.Sound.Updaters
{
	public class BreakableEffectSoundMarkerUpdater : IUpdater
	{
		private readonly BattleCameraModel _cameraModel;

		private readonly SoundMarkersModel _soundMarkersModel;

		private readonly MarkerViewDescription _markerDescription;

		private readonly SoundMarkerDescription _soundMarkerDescription;

		private readonly BreakableEffectData _effectData;

		private readonly BreakableColliderView _view;

		private SoundMarkerModel _soundMarkerModel;

		private bool _wasHit;

		public BreakableEffectSoundMarkerUpdater(BattleCameraModel cameraModel, SoundMarkersModel soundMarkersModel, BreakableEffectData effectData, MarkerViewDescriptions markerViewDescriptions, SoundMarkerViewDescriptions soundMarkerViewDescriptions, BreakableColliderView view, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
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
