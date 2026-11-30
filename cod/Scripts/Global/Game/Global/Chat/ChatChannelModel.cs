using System;
using System.Collections.Generic;

namespace Game.Global.Chat
{
	public class ChatChannelModel
	{
		private static readonly Predicate<ChatMessageModel> _alwaysTrue;

		private readonly int _capacity;

		private readonly List<ChatMessageModel> _addedGen0;

		private readonly List<ChatMessageModel> _addedGen1;

		private readonly Dictionary<long, HashSet<string>> _spamTexts;

		public readonly SortedList<int, IChatMessageSource> Sources;

		public readonly List<ChatMessageModel> Messages;

		public Predicate<ChatMessageModel> Filter;

		public ChatInputModel ChatInputModel;

		private bool _hasNotification;

		private bool _isReorderedGen0;

		private bool _isReorderedGen1;

		public long SinceTs;

		public bool IsNotificationAllowed;

		public bool IsHiddenWhileEmpty;

		public long LastMessageReceivedTs { get; private set; }

		public IChatAuthorColorRule[] AuthorColorRules { get; set; }

		public ChatSpamRules SpamRules { get; set; }

		public bool HasNewMessageNotification
		{
			get
			{
				return false;
			}
		}

		public int Capacity
		{
			get
			{
				return 0;
			}
		}

		public List<ChatMessageModel> MessagesToPrint
		{
			get
			{
				return null;
			}
		}

		public bool IsReordered
		{
			get
			{
				return false;
			}
		}

		public ChatChannelModel(int capacity)
		{
		}

		public void IterateSources()
		{
		}

		public void AddMessages(IEnumerable<ChatMessageModel> messages)
		{
		}

		private bool IsSpam(ChatMessageModel message)
		{
			return false;
		}

		private bool RemoveAuthorMessagesWithText(long authorPublicId, string text)
		{
			return false;
		}

		private void AddMessage(ChatMessageModel message)
		{
		}

		private int GetInsertIndex(long ts)
		{
			return 0;
		}

		public void IncrementGeneration()
		{
		}

		public void SetHasNewMessageNotification(bool hasNewMessageNotification)
		{
		}

		public void Clear()
		{
		}
	}
}
