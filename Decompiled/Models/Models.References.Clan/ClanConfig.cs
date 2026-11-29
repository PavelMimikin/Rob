using References.Attributes;

namespace Models.References.Clan;

[BinarySerializable]
public class ClanConfig
{
	public int MaxDescriptionLength { get; }

	public int CreateCoinsAmount { get; }

	public long CreateClanCooldown { get; }

	public long JoinClanCooldown { get; }

	public int MaxMembersCount { get; }

	public int ClanMaxRequestsCount { get; }

	public long RequestExpirationTime { get; }

	public long InviteExpirationTime { get; }

	public int AvailableForJoinClansListMaxCount { get; }

	public ExpiringResourceDescription GetInfoResourceDescription { get; }

	public ClanConfig(int maxDescriptionLength, int createCoinsAmount, long createClanCooldown, long joinClanCooldown, int maxMembersCount, int clanMaxRequestsCount, long requestExpirationTime, long inviteExpirationTime, int availableForJoinClansListMaxCount, ExpiringResourceDescription getInfoResourceDescription)
	{
	}
}
