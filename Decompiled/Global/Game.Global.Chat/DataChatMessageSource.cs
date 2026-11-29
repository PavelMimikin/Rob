using System;
using System.Collections.Generic;
using Framework.Core.Now;
using Game.Global.Chat.BlackList;
using Models.Data.Chat;

namespace Game.Global.Chat;

public class DataChatMessageSource : IUpdatedChatMessageSource, IChatMessageSource
{
	private readonly ChatMessagesData _chatMessagesData;

	private readonly BlackListModel _blackListModel;

	private readonly ChatSourceSettings _chatSourceSettings;

	private readonly BadWordsFilterModel _badWordsFilter;

	private readonly INow _now;

	private readonly IChatAuthorColorRule[] _authorColorRules;

	private readonly bool _gatherInitialMessages;

	private readonly Func<bool> _isInited;

	private readonly int _capacity;

	private int _currentDataIndex;

	private long _sinceTs;

	public List<ChatMessageModel> NewMessageAdded { get; }

	public bool ShouldRaiseNotification => false;

	public DataChatMessageSource(ChatMessagesData chatMessagesData, BlackListModel blackListModel, BadWordsFilterModel badWordsFilter, ChatSourceSettings chatSourceSettings, INow now, IChatAuthorColorRule[] authorColorRules, bool gatherInitialMessages, Func<bool> isInited = null)
	{
	}

	private int InitializeIndex()
	{
		return 0;
	}

	private int GetFirstDataIndex()
	{
		return 0;
	}

	public void Update()
	{
	}

	private void PostMessagesInRange(int fromIndex, int toIndex)
	{
	}

	private void PostMessage(ChatMessageData messageData, bool useCurrentTime)
	{
	}

	private int GetNextIndex(int index)
	{
		return 0;
	}

	public void Clear()
	{
	}
}
