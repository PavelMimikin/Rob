using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;

namespace Game.Global.CustomizeScene
{
	public class CustomizeSceneResetSceneRotationModelUpdater : IUpdater
	{
		private readonly SkinCenterSceneModel _skinCenterDialogModel;

		private readonly CustomizeSceneRotationModel _rotationModel;

		private readonly CustomizeSceneRotationView<SkinCenterCameraType> _rotateView;

		public CustomizeSceneResetSceneRotationModelUpdater(CustomizeSceneRotationModel rotationModel, CustomizeSceneRotationView<SkinCenterCameraType> rotateView, SkinCenterSceneModel skinCenterDialogModel)
		{
		}

		public void Update()
		{
		}
	}
}
