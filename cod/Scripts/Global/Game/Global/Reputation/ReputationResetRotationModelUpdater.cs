using Core.Updater;
using Game.Global.CustomizeScene;

namespace Game.Global.Reputation
{
	public class ReputationResetRotationModelUpdater : IUpdater
	{
		private readonly CustomizeSceneRotationModel _rotationModel;

		private readonly ReputationSceneModel _reputationSceneModel;

		private ReputationCameraType _wasCameraType;

		private bool _needUseResetRotation;

		private float _wasResetRotation;

		public ReputationResetRotationModelUpdater(ReputationDialogModel dialogModel, CustomizeSceneRotationModel rotationModel)
		{
		}

		public void Update()
		{
		}
	}
}
