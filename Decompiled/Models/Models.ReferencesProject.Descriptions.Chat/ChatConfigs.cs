using Models.References;
using Models.References.Chat;

namespace Models.ReferencesProject.Descriptions.Chat;

public static class ChatConfigs
{
	public static ChatConfig Default { get; }

	private static ChatConfig New(int maxMessageLength, int locationChatMaxMessagesCount, int partyChatMaxMessagesCount, int clanChatMaxMessagesCount, int copsChatMaxMessagesCount, int privateChatMaxMessagesCount, int realmChatMaxMessagesCount, int privateChatUsersCount, long privateChatExpirationTime, int blacklistSize, ExpiringResourceDescription sendMessageExpiringResource, ExpiringResourceDescription sendMessageInRealmExpiringResource, int chatRequiredImprisonmentYears)
	{
		return null;
	}
}
