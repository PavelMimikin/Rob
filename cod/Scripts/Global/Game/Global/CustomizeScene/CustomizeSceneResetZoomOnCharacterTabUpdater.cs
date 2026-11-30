using Core.Updater;
using Game.Global.SkinCenter.Scene;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;

namespace Game.Global.CustomizeScene
{
	public class CustomizeSceneResetZoomOnCharacterTabUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly SkinCenterCharacterZoomView _view;

		private CharacterTabDescription _wasTab;

		public CustomizeSceneResetZoomOnCharacterTabUpdater(SkinCenterDialogModel dialogModel, SkinCenterCharacterZoomView view)
		{
		}

		public void Update()
		{
		}

		private static CharacterTabDescription GetTab(SkinCenterTab tab)
		{
			return null;
		}
	}
}
