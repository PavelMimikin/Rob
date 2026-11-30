using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Data.Chat;

namespace Game.Global.Chat
{
	public class PrivateChatChannelsModel
	{
		private const int _defaultCapacity = 50;

		[CompilerGenerated]
		private readonly Dictionary<long, PrivateChannel> _003CPrivateChannels_003Ek__BackingField;

		public PrivateChannel SelectedChannel;

		public bool IsAnyNotificationAllowed;

		public bool IsHiddenWhileEmpty;

		private static readonly Predicate<ChatMessageModel> _alwaysFalse;

		public Dictionary<long, PrivateChannel> PrivateChannels
		{
			[CompilerGenerated]
			get
			{
				return _003CPrivateChannels_003Ek__BackingField;
			}
		}

		public IChatAuthorColorRule[] AuthorColorRules { get; set; }

		public bool HasNewMessageNotification
		{
			get
			{
				return false;
			}
		}

		public void TryAddTemporaryChannel(long publicId, string nickname, PrivateChatContext chatContext)
		{
		}

		public void Refresh(long publicId, PrivateChatUserData userData, PrivateChatContext chatContext)
		{
		}

		public void Remove(long publicId)
		{
		}

		private static bool Filter(ChatMessageModel msg, long publicId, PrivateChatContext chatContext)
		{
			return false;
		}
	}
}
