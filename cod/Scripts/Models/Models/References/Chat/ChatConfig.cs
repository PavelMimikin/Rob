using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Chat
{
	[BinarySerializable]
	public class ChatConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxMessageLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CLocationChatMaxMessagesCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPartyChatMaxMessagesCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CClanChatMaxMessagesCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCopsChatMaxMessagesCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPrivateChatMaxMessagesCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRealmChatMaxMessagesCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPrivateChatUsersCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CPrivateChatExpirationTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBlacklistSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceDescription _003CSendMessageExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceDescription _003CSendMessageInRealmExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CChatRequiredImprisonmentYears_003Ek__BackingField;

		public int MaxMessageLength
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxMessageLength_003Ek__BackingField;
			}
		}

		public int LocationChatMaxMessagesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationChatMaxMessagesCount_003Ek__BackingField;
			}
		}

		public int PartyChatMaxMessagesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyChatMaxMessagesCount_003Ek__BackingField;
			}
		}

		public int ClanChatMaxMessagesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CClanChatMaxMessagesCount_003Ek__BackingField;
			}
		}

		public int CopsChatMaxMessagesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CCopsChatMaxMessagesCount_003Ek__BackingField;
			}
		}

		public int PrivateChatMaxMessagesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CPrivateChatMaxMessagesCount_003Ek__BackingField;
			}
		}

		public int RealmChatMaxMessagesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmChatMaxMessagesCount_003Ek__BackingField;
			}
		}

		public int PrivateChatUsersCount
		{
			[CompilerGenerated]
			get
			{
				return _003CPrivateChatUsersCount_003Ek__BackingField;
			}
		}

		public long PrivateChatExpirationTime
		{
			[CompilerGenerated]
			get
			{
				return _003CPrivateChatExpirationTime_003Ek__BackingField;
			}
		}

		public int BlacklistSize
		{
			[CompilerGenerated]
			get
			{
				return _003CBlacklistSize_003Ek__BackingField;
			}
		}

		public ExpiringResourceDescription SendMessageExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CSendMessageExpiringResource_003Ek__BackingField;
			}
		}

		public ExpiringResourceDescription SendMessageInRealmExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CSendMessageInRealmExpiringResource_003Ek__BackingField;
			}
		}

		public int ChatRequiredImprisonmentYears
		{
			[CompilerGenerated]
			get
			{
				return _003CChatRequiredImprisonmentYears_003Ek__BackingField;
			}
		}

		public ChatConfig(int maxMessageLength, int locationChatMaxMessagesCount, int partyChatMaxMessagesCount, int clanChatMaxMessagesCount, int copsChatMaxMessagesCount, int privateChatMaxMessagesCount, int realmChatMaxMessagesCount, int privateChatUsersCount, long privateChatExpirationTime, int blacklistSize, ExpiringResourceDescription sendMessageExpiringResource, ExpiringResourceDescription sendMessageInRealmExpiringResource, int chatRequiredImprisonmentYears)
		{
		}
	}
}
