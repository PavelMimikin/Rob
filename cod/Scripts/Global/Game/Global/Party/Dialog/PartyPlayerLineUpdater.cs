using Core.Updater;
using Models.Models.PublicId;

namespace Game.Global.Party.Dialog
{
	public class PartyPlayerLineUpdater : IUpdater
	{
		private enum Status
		{
			InParty = 0,
			Invited = 1,
			Empty = 2,
			InPartyOtherLayer = 3
		}

		private readonly int _index;

		private readonly PartyPlayerLineView _partyPlayerLineView;

		private readonly PartyManagerDialogModel _partyManagerDialogModel;

		private readonly PartyModel _partyModel;

		private readonly PublicIdModel _publicIdModel;

		private readonly RealmBattleStateModel _realmBattleStateModel;

		private Status _lastStatus;

		private PartyPlayerLineView.PartyMemberCheckStatus _checkStatus;

		private PartyPlayerLineView.NicknameState _nicknameState;

		public PartyPlayerLineUpdater(int index, PartyPlayerLineView partyPlayerLineView, PartyManagerDialogModel partyManagerDialogModel, GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}

		private Status GetState()
		{
			return Status.InParty;
		}

		private PartyPlayerLineView.PartyMemberCheckStatus GetStateInParty(PartyMemberModel partyMemberModel, bool isThisPlayerLine)
		{
			return PartyPlayerLineView.PartyMemberCheckStatus.Context;
		}

		private void UpdateLeadership(bool isLead)
		{
		}

		private void UpdateInPartyState(PartyPlayerLineView.PartyMemberCheckStatus status)
		{
		}

		private void UpdateLeaveButtonView()
		{
		}

		private void SetStatusState(PartyPlayerLineView.PartyMemberCheckStatus checkStatus)
		{
		}

		private void SetNicknameState(PartyPlayerLineView.NicknameState nicknameState)
		{
		}

		private void UpdateNickname(string clanTag, string nickname)
		{
		}
	}
}
