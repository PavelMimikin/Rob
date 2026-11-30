using Core.Updater;
using Game.Global;
using Game.Global.SkinCenter.Customization.Models;

namespace Game.MainMenu
{
	public class MainMenuLoadingModelUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly MainMenuGlobalModel _mainMenuGlobalModel;

		private readonly ISkinLoadingModel _maleLoadingModel;

		private readonly ISkinLoadingModel _femaleLoadingModel;

		private bool _initialized;

		public MainMenuLoadingModelUpdater(GlobalModel globalModel, MainMenuGlobalModel mainMenuGlobalModel, MainMenuModel mainMenuModel)
		{
		}

		public void Update()
		{
		}

		private bool IsSelectedCharacterLoaded()
		{
			return false;
		}
	}
}
