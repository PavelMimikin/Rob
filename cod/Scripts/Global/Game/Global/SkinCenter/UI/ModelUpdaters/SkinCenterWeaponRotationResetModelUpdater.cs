using Core.Updater;
using Game.Global.CustomizeScene;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;

namespace Game.Global.SkinCenter.UI.ModelUpdaters
{
	public class SkinCenterWeaponRotationResetModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly CustomizeSceneRotationModel _rotationModel;

		private string _currentSkinId;

		private string _currentBaseId;

		public SkinCenterWeaponRotationResetModelUpdater(SkinCenterDialogModel dialogModel, CustomizeSceneRotationModel rotationModel)
		{
		}

		public void Update()
		{
		}

		private bool IsWeaponTab(SkinCenterTab tab)
		{
			return false;
		}
	}
}
