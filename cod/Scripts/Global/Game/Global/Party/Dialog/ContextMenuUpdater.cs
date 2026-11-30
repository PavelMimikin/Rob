using Core.Updater;
using Game.Global.Chat.BlackList;

namespace Game.Global.Party.Dialog
{
	public class ContextMenuUpdater : IUpdater
	{
		private readonly PartyManagerDialogView _dialogView;

		private readonly PartyManagerDialogModel _partyManagerDialogModel;

		private readonly PartyModel _partyModel;

		private readonly RealmBattleStateModel _realmBattleStateModel;

		private readonly BlackListModel _blackListModel;

		private int _lastCallerIndex;

		public ContextMenuUpdater(PartyManagerDialogView dialogView, PartyManagerDialogModel partyManagerDialogModel, PartyModel partyModel, RealmBattleStateModel realmBattleStateModel, BlackListModel blackListModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateButtonsView()
		{
		}
	}
}
