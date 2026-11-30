using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Global.UserColor;

namespace Game.Global.Chat
{
	public class SystemChatMessageSource : IChatMessageSource
	{
		public struct Builder
		{
			private SystemChatMessageSource _source;

			private ChatMessageModel _message;

			public Builder(SystemChatMessageSource source, ChatMessageModel message)
			{
				_source = null;
				_message = null;
			}

			public Builder WithAuthor(string author, UserColorType authorNicknameColorType, string clanTag = "", long publicId = 0L)
			{
				return default(Builder);
			}

			public Builder WithTime(long receiveTs)
			{
				return default(Builder);
			}

			public Builder AttachUser(long publicId, string clanTag, string nickname)
			{
				return default(Builder);
			}

			public void Print()
			{
			}
		}

		[CompilerGenerated]
		private readonly List<ChatMessageModel> _003CNewMessageAdded_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CShouldRaiseNotification_003Ek__BackingField;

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
			[CompilerGenerated]
			get
			{
				return _003CShouldRaiseNotification_003Ek__BackingField;
			}
		}

		public SystemChatMessageSource(bool shouldRaiseNotification)
		{
		}

		public Builder NewMessage(string message, ChatMessageType type)
		{
			return default(Builder);
		}

		public void Clear()
		{
		}
	}
}
