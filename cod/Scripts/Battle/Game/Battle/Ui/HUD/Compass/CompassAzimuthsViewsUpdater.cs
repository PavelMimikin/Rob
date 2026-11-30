using Core.Updater;
using Game.Battle.Entities.Player.Camera;

namespace Game.Battle.Ui.HUD.Compass
{
	public class CompassAzimuthsViewsUpdater : IUpdater
	{
		private const float _yawFullRound = 360f;

		private const float _azimuthYawOffset = 180f;

		private readonly CompassView _compassView;

		private readonly BattleCameraModel _cameraModel;

		public CompassAzimuthsViewsUpdater(CompassView compassView, BattleCameraModel cameraModel)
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
