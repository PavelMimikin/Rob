using Core.Pool;
using Core.Updater;
using Game.Locations;
using Models.Models.SecurityAlarm;

namespace Game.Battle.Markers.Sound.Updaters
{
	public class SecurityAlarmSoundMarkerUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private SecurityAlarmModel _securityAlarmModel;

		private SoundMarkersModel _soundMarkersModel;

		private SoundMarkerDescription _soundMarkerDescription;

		private SoundMarkerModel _soundMarkerModel;

		private bool _isAlarm;

		public SecurityAlarmSoundMarkerUpdater Init(SecurityAlarmModel securityAlarmModel, SoundMarkersModel soundMarkersModel, LocationScreenViewModel locationScreenViewModel, SoundMarkerViewDescriptions soundMarkerViewDescriptions)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateIsAlarm(bool isAlarm)
		{
		}

		public void Stop()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
