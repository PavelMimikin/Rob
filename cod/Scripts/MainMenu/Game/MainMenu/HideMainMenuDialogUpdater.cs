using Core.Updater;
using Game.Global;
using Game.Global.Checkers;

namespace Game.MainMenu
{
	public class HideMainMenuDialogUpdater : IUpdater
	{
		private readonly MainMenuDialogView _view;

		private readonly ScreenOpenChecker _checker;

		public HideMainMenuDialogUpdater(MainMenuDialogView view, GlobalModel globalModel, MainMenuModel mainMenuModel)
		{
		}

		public void Update()
		{
		}
	}
}
