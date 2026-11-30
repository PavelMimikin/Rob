using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Building.Models;
using Game.Battle.Entities.SecurityAlarm;
using Game.Battle.Markers;
using Game.Battle.Markers.Spectator;
using Models.Models.Camera;
using Models.Models.SecurityAlarm;
using Models.References.Camera;

namespace Game.Battle.EntityModel.Building
{
	public class CameraDetectUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private const float _exp = 0.001f;

		private const long _cameraAttentionDuration = 3000L;

		private LocationCameraDescription _cameraDescription;

		private CameraModel _cameraModel;

		private MarkersModel _markersModel;

		private CameraViewDescriptions _cameraViewDescriptions;

		private CameraZoneTriggerModel _triggerModel;

		private INow _now;

		private SecurityAlarmModel _securityAlarmModel;

		private SpectatorMarkerModel _spectatorMarker;

		private bool _isVisible;

		private int _markerId;

		public CameraDetectUpdater Init(LocationCameraDescription cameraDescription, CameraModel cameraModel, SecurityAlarmModel securityAlarmModel, MarkersModel markersModel, CameraViewDescriptions cameraViewDescriptions, CameraZoneTriggerModel triggerModel, INow now)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		public void Stop()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateVisible(bool isVisible)
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
