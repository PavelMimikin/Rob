using System.Collections.Generic;

namespace Game.Global.Chat
{
	public interface IChatMessageSource
	{
		List<ChatMessageModel> NewMessageAdded { get; }

		bool ShouldRaiseNotification { get; }

		void Clear();
	}
}
