using Core.Updater;
using Game.Battle.Entities.Player.Camera;

namespace Game.Battle.Ui.HUD.Compass
{
	public class CompassMarkerModelsUpdater : IUpdater
	{
		private const float _yawFullRound = 360f;

		private readonly CompassMarkersModel _markersModel;

		private readonly BattleCameraModel _cameraModel;

		public CompassMarkerModelsUpdater(CompassMarkersModel markersModel, BattleCameraModel cameraModel)
		{
		}

		public void Update()
		{
		}

		private static float YawToNormalized(float markerYaw, float cameraYaw)
		{
			return 0f;
		}
	}
}
