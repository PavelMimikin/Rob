using Core.Updater;
using Game.Global.CustomizeScene;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterWeaponRollRotationInputUpdater : IUpdater
	{
		private readonly SkinCenterRotationView _rollRotationView;

		private readonly SkinCenterDelayedRotationResetView _delayedRotationResetView;

		private readonly SceneRotationInputModel _rotationInputModel;

		private readonly CustomizeSceneRotationModel _rollRotationModel;

		private float _resetDelay;

		public SkinCenterWeaponRollRotationInputUpdater(SkinCenterRotationView rollRotationView, SkinCenterDelayedRotationResetView delayedRotationResetView, SceneRotationInputModel rotationInputModel, CustomizeSceneRotationModel rollRotationModel)
		{
		}

		public void Update()
		{
		}
	}
}
