using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.SkinCenter;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterVehicleCameraStateViewUpdater : IUpdater
	{
		private readonly SkinCenterSceneView _skinCenterView;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly CarSkinViewDescriptions _carSkinViewDescriptions;

		private readonly HelicopterSkinViewDescriptions _helicopterSkinViewDescriptions;

		public SkinCenterVehicleCameraStateViewUpdater(SkinCenterSceneView skinCenterView, SkinCenterSceneModel skinCenterSceneModel, CarSkinViewDescriptions carSkinViewDescriptions, HelicopterSkinViewDescriptions helicopterSkinViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private bool GetCameraType(out SkinCenterVehicleCameraType cameraType)
		{
			cameraType = default(SkinCenterVehicleCameraType);
			return false;
		}
	}
}
