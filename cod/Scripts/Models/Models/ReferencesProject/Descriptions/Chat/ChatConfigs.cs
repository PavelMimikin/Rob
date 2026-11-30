using System.Runtime.CompilerServices;
using Models.References;
using Models.References.Chat;

namespace Models.ReferencesProject.Descriptions.Chat
{
	public static class ChatConfigs
	{
		[CompilerGenerated]
		private static readonly ChatConfig _003CDefault_003Ek__BackingField;

		public static ChatConfig Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		private static ChatConfig New(int maxMessageLength, int locationChatMaxMessagesCount, int partyChatMaxMessagesCount, int clanChatMaxMessagesCount, int copsChatMaxMessagesCount, int privateChatMaxMessagesCount, int realmChatMaxMessagesCount, int privateChatUsersCount, long privateChatExpirationTime, int blacklistSize, ExpiringResourceDescription sendMessageExpiringResource, ExpiringResourceDescription sendMessageInRealmExpiringResource, int chatRequiredImprisonmentYears)
		{
			return null;
		}
	}
}
