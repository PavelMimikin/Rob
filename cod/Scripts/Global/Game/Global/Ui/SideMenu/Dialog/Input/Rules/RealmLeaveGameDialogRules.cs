using Game.Common;
using Game.Global.ModalDialog;
using Game.Shared;

namespace Game.Global.UI.SideMenu.Dialog.Input.Rules
{
	public class RealmLeaveGameDialogRules
	{
		private readonly GlobalScreenContent _globalScreenContent;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly RealmBattleStateModel _realmBattleStateModel;

		private readonly EndGameModel _endGameModel;

		public RealmLeaveGameDialogRules(GlobalScreenContent globalScreenContent, GlobalModel globalModel, NetworkStatusModel networkStatusModel)
		{
		}

		public void OpenLeaveGameDialog()
		{
		}

		private void QuitGame()
		{
		}

		private void ToMainMenu()
		{
		}

		private bool Validator()
		{
			return false;
		}
	}
}
