using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterSceneCameraModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private SkinCenterCameraType? _wasCameraType;

		public SkinCenterSceneCameraModelUpdater(SkinCenterDialogModel dialogModel)
		{
		}

		public void Update()
		{
		}

		private SkinCenterCameraType GetCameraType(SkinCenterTab tab)
		{
			return SkinCenterCameraType.Disable;
		}

		private SkinCenterCameraType GetPackPreviewCameraType()
		{
			return SkinCenterCameraType.Disable;
		}

		private SkinCenterCameraType GetBattlePassPreviewCameraType()
		{
			return SkinCenterCameraType.Disable;
		}

		private static SkinCenterCameraType ToBattlePassPreviewCameraType(SkinCenterCameraType cameraType)
		{
			return SkinCenterCameraType.Disable;
		}

		private static SkinCenterCameraType ToPackPreviewCameraType(SkinCenterCameraType cameraType)
		{
			return SkinCenterCameraType.Disable;
		}

		private SkinCenterCameraType GetNavigationCameraTab(SkinCenterNavigationTabs navigationTab)
		{
			return SkinCenterCameraType.Disable;
		}
	}
}
