using Core.Updater;
using Game.Global.Party;

namespace Game.Global.Chat
{
	public class MiniChatActiveUpdater : IUpdater
	{
		private readonly ChatsModel _chatsModel;

		private readonly PartyModel _partyModel;

		private readonly ChatHudView _chatHudView;

		private readonly bool _hasState;

		private readonly ChatDialogModel _chatDialogModel;

		private bool _showMiniChat;

		private int _membersCount;

		public MiniChatActiveUpdater(GlobalModel globalModel, ChatHudView chatHudView)
		{
		}

		public void Update()
		{
		}
	}
}
