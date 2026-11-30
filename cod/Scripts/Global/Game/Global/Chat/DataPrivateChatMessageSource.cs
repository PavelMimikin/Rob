using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Now;
using Models.Data.Chat;

namespace Game.Global.Chat
{
	public class DataPrivateChatMessageSource : IUpdatedChatMessageSource, IChatMessageSource
	{
		private readonly PrivateChatMessagesData _chatMessagesData;

		private readonly PrivateChatUsersData _chatUsersData;

		private readonly ChatSourceSettings _chatSourceSettings;

		private readonly BadWordsFilterModel _badWordsFilter;

		private readonly IChatAuthorColorRule[] _authorColorRules;

		private readonly INow _now;

		private long _sinceTs;

		[CompilerGenerated]
		private readonly List<ChatMessageModel> _003CNewMessageAdded_003Ek__BackingField;

		public List<ChatMessageModel> NewMessageAdded
		{
			[CompilerGenerated]
			get
			{
				return _003CNewMessageAdded_003Ek__BackingField;
			}
		}

		public bool ShouldRaiseNotification
		{
			get
			{
				return false;
			}
		}

		public DataPrivateChatMessageSource(PrivateChatMessagesData chatMessagesData, PrivateChatUsersData chatUsersData, ChatSourceSettings chatSourceSettings, BadWordsFilterModel badWordsFilter, INow now, IChatAuthorColorRule[] authorColorRules)
		{
		}

		public void Update()
		{
		}

		private ChatMessageModel CreateMessage(PrivateChatMessageData messageData)
		{
			return null;
		}

		public void Clear()
		{
		}
	}
}
