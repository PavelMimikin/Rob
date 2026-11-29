using System;
using System.Collections.Generic;
using Models.Data.Chat;

namespace Game.Global.Chat;

public class PrivateChatChannelsModel
{
	private const int _defaultCapacity = 50;

	public PrivateChannel SelectedChannel;

	public bool IsAnyNotificationAllowed;

	public bool IsHiddenWhileEmpty;

	private static readonly Predicate<ChatMessageModel> _alwaysFalse;

	public Dictionary<long, PrivateChannel> PrivateChannels { get; }

	public IChatAuthorColorRule[] AuthorColorRules { get; set; }

	public bool HasNewMessageNotification => false;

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
