using Core.Updater;
using Game.Global;

namespace Game.MainMenu
{
	public class MainMenuViewEnableUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly MainMenuSceneView _mainMenuScreenView;

		private bool _isEnabled;

		public MainMenuViewEnableUpdater(GlobalModel globalModel, MainMenuSceneView mainMenuSceneView)
		{
		}

		public void Update()
		{
		}

		private bool IsMainCameraEnabled()
		{
			return false;
		}
	}
}
