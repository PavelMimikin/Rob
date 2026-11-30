using Game.Global;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Shared;
using Network.Connection;
using UI;

namespace Game.Battle.SideMenu
{
	public class LeaveFromBattleDialogRules
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly GlobalLocalizationKeys _localizationKeys;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly RealmBattleStateModel _realmBattleStateModel;

		private readonly EndGameModel _endGameModel;

		private readonly IRoomConnection _battleRoomConnection;

		private readonly BattleModel _battleModel;

		private bool _isRequesting;

		public LeaveFromBattleDialogRules(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, GlobalLocalizationKeys localizationKeys, NetworkStatusModel networkStatusModel, IRoomConnection battleRoomConnection, BattleModel battleModel)
		{
		}

		public void OpenLeaveGameDialog()
		{
		}

		private Text GetLeaveGameDescription()
		{
			return null;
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
