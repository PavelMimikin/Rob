using Core.Updater;
using Game.Global.Party;
using Models.Models.RegionUserBattleRoom;

namespace Game.Global.Chat
{
	public class ChatPositionByMembersUpdater : IUpdater
	{
		private readonly PartyModel _partyModel;

		private readonly RegionUserBattleRoomModel _battleRoomModel;

		private readonly ChatDialogView _view;

		public ChatPositionByMembersUpdater(PartyModel partyModel, ChatDialogView view, RegionUserBattleRoomModel battleRoomModel)
		{
		}

		public void Update()
		{
		}
	}
}
