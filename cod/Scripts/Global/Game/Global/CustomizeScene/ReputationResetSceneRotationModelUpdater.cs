using Core.Updater;
using Game.Global.Reputation;
using Game.Global.SkinCenter.UI.Models;

namespace Game.Global.CustomizeScene
{
	public class ReputationResetSceneRotationModelUpdater : IUpdater
	{
		private readonly SkinCenterSceneModel _skinCenterDialogModel;

		private readonly CustomizeSceneRotationModel _rotationModel;

		private readonly CustomizeSceneRotationView<ReputationCameraType> _rotateView;

		private readonly ReputationSceneModel _reputationSceneModel;

		public ReputationResetSceneRotationModelUpdater(CustomizeSceneRotationModel rotationModel, CustomizeSceneRotationView<ReputationCameraType> rotateView, ReputationSceneModel reputationSceneModel)
		{
		}

		private float GetRotation()
		{
			return 0f;
		}

		public void Update()
		{
		}
	}
}
