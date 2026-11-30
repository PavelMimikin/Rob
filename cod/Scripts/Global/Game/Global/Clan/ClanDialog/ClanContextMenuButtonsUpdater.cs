using Core.Updater;
using Game.Global.Chat.BlackList;
using Game.Global.Clan.Model;
using Game.Global.Party;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanContextMenuButtonsUpdater : IUpdater
	{
		private readonly RealmBattleStateModel _battleStateModel;

		private readonly ClanDialogModel _dialogModel;

		private readonly ClanModel _clanModel;

		private readonly PartyModel _partyModel;

		private readonly ClanParticipantContextMenuView _view;

		private readonly BlackListModel _blackListModel;

		public ClanContextMenuButtonsUpdater(RealmBattleStateModel battleStateModel, ClanDialogModel dialogModel, ClanModel clanModel, PartyModel partyModel, ClanParticipantContextMenuView view, BlackListModel blackListModel)
		{
		}

		public void Update()
		{
		}

		private bool GetCanInviteToParty()
		{
			return false;
		}
	}
}
