using References.Attributes;

namespace Models.References.Chat;

[BinarySerializable]
public class ChatConfig
{
	public int MaxMessageLength { get; }

	public int LocationChatMaxMessagesCount { get; }

	public int PartyChatMaxMessagesCount { get; }

	public int ClanChatMaxMessagesCount { get; }

	public int CopsChatMaxMessagesCount { get; }

	public int PrivateChatMaxMessagesCount { get; }

	public int RealmChatMaxMessagesCount { get; }

	public int PrivateChatUsersCount { get; }

	public long PrivateChatExpirationTime { get; }

	public int BlacklistSize { get; }

	public ExpiringResourceDescription SendMessageExpiringResource { get; }

	public ExpiringResourceDescription SendMessageInRealmExpiringResource { get; }

	public int ChatRequiredImprisonmentYears { get; }

	public ChatConfig(int maxMessageLength, int locationChatMaxMessagesCount, int partyChatMaxMessagesCount, int clanChatMaxMessagesCount, int copsChatMaxMessagesCount, int privateChatMaxMessagesCount, int realmChatMaxMessagesCount, int privateChatUsersCount, long privateChatExpirationTime, int blacklistSize, ExpiringResourceDescription sendMessageExpiringResource, ExpiringResourceDescription sendMessageInRealmExpiringResource, int chatRequiredImprisonmentYears)
	{
	}
}
