using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.SkinCenter;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterWeaponZoomCameraViewUpdater : IUpdater
	{
		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly WeaponBaseViewDescriptions _baseViewDescriptions;

		private readonly SkinCenterWeaponZoomCamerasView _weaponZoomCameras;

		private readonly SkinCenterWeaponZoomCamerasView _packPreviewWeaponZoomCameras;

		private readonly SkinCenterWeaponZoomCamerasView _battlePassPreviewWeaponZoomCameras;

		private string _currentId;

		private SkinCenterWeaponZoomCamerasView _currentZoomCameras;

		private WeaponBaseViewDescription _lastViewDescription;

		private WeaponBaseViewDescription _currentViewDescription;

		private bool _enableAnimation;

		private float _zoomOutDistance;

		private float _zoomInDistance;

		private float _toZoomInDistance;

		private float _toZoomOutDistance;

		public SkinCenterWeaponZoomCameraViewUpdater(SkinCenterDialogModel dialogModel, WeaponBaseViewDescriptions baseViewDescriptions, SkinCenterWeaponZoomCamerasView weaponZoomCameras, SkinCenterWeaponZoomCamerasView packPreviewWeaponZoomCameras, SkinCenterWeaponZoomCamerasView battlePassPreviewWeaponZoomCameras)
		{
		}

		public void Update()
		{
		}

		private void UpdateZoomValues(string currentBaseId, SkinCenterWeaponZoomCamerasView zoomCameras)
		{
		}

		private void RecalculateZoomValues(string currentBaseId, bool isSameZoomCameras)
		{
		}

		private void AnimateZoomDistances()
		{
		}
	}
}
