using Framework.Replication.Enum;
using Models.References.Clan;

namespace Models.ReferencesProject.Descriptions.Clan;

public static class ClanRankDescriptions
{
	private static readonly Enum<ClanRankDescription> _enum;

	public static ReadOnlyEnum<ClanRankDescription> Enum => null;

	public static ClanRankDescription Rank0 { get; }

	public static ClanRankDescription Rank1 { get; }

	public static ClanRankDescription Rank2 { get; }

	public static ClanRankDescription Rank3 { get; }

	public static ClanRankDescription ClanCreatorRank => null;

	public static ClanRankDescription ClanJoinRank => null;

	public static ClanRankDescription AfterChangeLeaderRank => null;

	public static ClanRankDescription[] OrderedRanks { get; }

	private static ClanRankDescription New(string id, bool canInviteAndManageRequests, bool canKickOut, bool canChangeRanks, bool canMakeLeader, bool canPublishAnnouncement, bool canChangeSettings, bool canParticipateInClanBattle, bool canKickFromClanBattle, bool canPlaceClanBattleBet)
	{
		return null;
	}
}
