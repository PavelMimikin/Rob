using Core.Updater;

namespace Game.Global.Chat
{
	public class ClearSelectedChatNotificationUpdater : IUpdater
	{
		private readonly ChatDialogModel _chatDialog;

		private readonly ChatsModel _chatsModel;

		public ClearSelectedChatNotificationUpdater(ChatDialogModel chatDialog, ChatsModel chatsModel)
		{
		}

		public void Update()
		{
		}
	}
}
