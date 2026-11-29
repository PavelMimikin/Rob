using System.Collections.Generic;
using Game.Global.UserColor;

namespace Game.Global.Chat;

public class SystemChatMessageSource : IChatMessageSource
{
	public struct Builder(SystemChatMessageSource source, ChatMessageModel message)
	{
		private SystemChatMessageSource _source = null;

		private ChatMessageModel _message = null;

		public Builder WithAuthor(string author, UserColorType authorNicknameColorType, string clanTag = "", long publicId = 0L)
		{
			return default;
		}

		public Builder WithTime(long receiveTs)
		{
			return default;
		}

		public Builder AttachUser(long publicId, string clanTag, string nickname)
		{
			return default;
		}

		public void Print()
		{
		}
	}

	public List<ChatMessageModel> NewMessageAdded { get; }

	public bool ShouldRaiseNotification { get; }

	public SystemChatMessageSource(bool shouldRaiseNotification)
	{
	}

	public Builder NewMessage(string message, ChatMessageType type)
	{
		return default;
	}

	public void Clear()
	{
	}
}
