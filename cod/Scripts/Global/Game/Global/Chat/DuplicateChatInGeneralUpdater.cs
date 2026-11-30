using Core;
using Core.Updater;

namespace Game.Global.Chat
{
	public class DuplicateChatInGeneralUpdater : IUpdater
	{
		private readonly ChatsModel _chats;

		private readonly IChatMessageSource _chatMessageSource;

		private readonly SystemChatPreference _chatId;

		private readonly int _order;

		private bool _wasDuplicating;

		public DuplicateChatInGeneralUpdater(ChatsModel chats, IChatMessageSource chatMessageSource, SystemChatPreference chatId, IRegisterDisposable registerDisposable, int order)
		{
		}

		public void Update()
		{
		}
	}
}
