using System.Collections.Generic;
using Framework.Core.Now;
using Models.Data.Chat;

namespace Game.Global.Chat;

public class DataPrivateChatMessageSource : IUpdatedChatMessageSource, IChatMessageSource
{
	private readonly PrivateChatMessagesData _chatMessagesData;

	private readonly PrivateChatUsersData _chatUsersData;

	private readonly ChatSourceSettings _chatSourceSettings;

	private readonly BadWordsFilterModel _badWordsFilter;

	private readonly IChatAuthorColorRule[] _authorColorRules;

	private readonly INow _now;

	private long _sinceTs;

	public List<ChatMessageModel> NewMessageAdded { get; }

	public bool ShouldRaiseNotification => false;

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
