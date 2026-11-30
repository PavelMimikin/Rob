using Core.Updater;
using Game.Global.CustomizeScene;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;

namespace Game.Global.SkinCenter.UI.ModelUpdaters
{
	public class SkinCenterResetRotationModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneModel _skinCenterDialogModel;

		private readonly CustomizeSceneRotationModel _rotationModel;

		private SkinCenterCameraType _wasCameraType;

		private bool _wasNavigation;

		public SkinCenterResetRotationModelUpdater(SkinCenterDialogModel dialogModel, CustomizeSceneRotationModel rotationModel)
		{
		}

		public void Update()
		{
		}
	}
}
