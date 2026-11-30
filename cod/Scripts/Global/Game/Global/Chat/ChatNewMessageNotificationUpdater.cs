using Core.Updater;

namespace Game.Global.Chat
{
	public class ChatNewMessageNotificationUpdater : IUpdater
	{
		private readonly ChatHudView _chatHudView;

		private readonly ChatsModel _chatsModel;

		public ChatNewMessageNotificationUpdater(ChatHudView chatHudView, ChatsModel chatsModel)
		{
		}

		public void Update()
		{
		}

		private bool HasNotification()
		{
			return false;
		}
	}
}
