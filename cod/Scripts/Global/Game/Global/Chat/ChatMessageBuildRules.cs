using Game.Global.UserColor;
using Models.Models.PublicId;

namespace Game.Global.Chat
{
	public class ChatMessageBuildRules
	{
		private readonly PublicIdModel _publicIdModel;

		private readonly ChatViewDescription _chatViewDescription;

		private readonly UserColorViewDescriptions _userColorViewDescriptions;

		public ChatMessageBuildRules(PublicIdModel publicIdModel, ChatViewDescription chatViewDescription, UserColorViewDescriptions userColorViewDescriptions)
		{
		}

		public string BuildAuthor(ChatMessageModel message)
		{
			return null;
		}

		public string BuildTime(ChatMessageModel message)
		{
			return null;
		}

		public ChatMessageContext.ParseSafety GetChatParseSafety(ChatMessageType type)
		{
			return ChatMessageContext.ParseSafety.NoParse;
		}
	}
}
