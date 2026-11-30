using Core.Updater;
using Game.Global.CustomizeScene;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;

namespace Game.Global.SkinCenter.UI.ModelUpdaters
{
	public class SkinCenterVehicleRotationResetModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterShopPackPreviewModel _previewModel;

		private readonly CustomizeSceneRotationModel _rotationModel;

		private string _selectedVehicleId;

		public SkinCenterVehicleRotationResetModelUpdater(SkinCenterDialogModel dialogModel, CustomizeSceneRotationModel rotationModel)
		{
		}

		public void Update()
		{
		}

		private string GetPackPreviewVehicleId()
		{
			return null;
		}
	}
}
