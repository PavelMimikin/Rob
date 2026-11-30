using Models.Models.UserRegion;

namespace Game.Global.Chat
{
	public class BadWordsFilterModel
	{
		private readonly UserRegionModel _userRegion;

		private readonly ChatsModel _chatsModel;

		private ChatViewDescription _chatViewDescription;

		public BadWordsFilterModel(UserRegionModel userRegion, ChatsModel chatsModel)
		{
		}

		public void SetChatViewDescription(ChatViewDescription chatViewDescription)
		{
		}

		public string FilterBadWords(string message)
		{
			return null;
		}
	}
}
