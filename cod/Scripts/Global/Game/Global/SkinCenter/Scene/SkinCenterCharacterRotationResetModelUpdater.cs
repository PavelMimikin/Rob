using Core.Updater;
using Game.Global.CustomizeScene;
using Game.Global.SkinCenter.ViewDescriptions;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterCharacterRotationResetModelUpdater : IUpdater
	{
		private readonly CustomizeSceneRotationModel _rotationModel;

		private readonly SkinCenterRotationView _rotateView;

		private WeaponBaseViewDescription _currentViewDescription;

		private string _currentSkinId;

		private string _currentBaseId;

		public SkinCenterCharacterRotationResetModelUpdater(CustomizeSceneRotationModel rotationModel, SkinCenterRotationView rotateView)
		{
		}

		public void Update()
		{
		}
	}
}
