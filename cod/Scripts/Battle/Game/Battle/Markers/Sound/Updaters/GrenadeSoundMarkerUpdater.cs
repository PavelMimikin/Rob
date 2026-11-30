using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.Entities.Grenade.Views;

namespace Game.Battle.Markers.Sound.Updaters
{
	public class GrenadeSoundMarkerUpdater : UpdaterPoolItem, IUpdater
	{
		private SoundMarkersModel _soundMarkersModel;

		private GrenadeClientModel _grenadeClientModel;

		private GrenadeView _grenadeView;

		private SoundMarkerModel _soundMarkerModel;

		private SoundMarkerDescription _soundMarkerDescription;

		private bool _isTriggered;

		public GrenadeSoundMarkerUpdater Init(SoundMarkersModel soundMarkersModel, GrenadeClientModel grenadeClientModel, GrenadeView grenadeView, SoundMarkerViewDescriptions soundMarkerViewDescriptions)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
