using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Clan;

[BinarySerializable]
public class ClanRankDescription : MyEnumItem
{
	public bool CanInviteAndManageRequests { get; }

	public bool CanKickOut { get; }

	public bool CanChangeRanks { get; }

	public bool CanMakeLeader { get; }

	public bool CanPublishAnnouncement { get; }

	public bool CanChangeSettings { get; }

	public bool CanParticipateInClanBattle { get; }

	public bool CanKickFromClanBattle { get; }

	public bool CanPlaceClanBattleBet { get; }

	public bool CanChangeAppointmentStartTime => false;

	public bool CanCancelBets => false;

	public ClanRankDescription(string id, int index, bool canInviteAndManageRequests, bool canKickOut, bool canChangeRanks, bool canMakeLeader, bool canPublishAnnouncement, bool canChangeSettings, bool canParticipateInClanBattle, bool canKickFromClanBattle, bool canPlaceClanBattleBet)
		: base(null, 0)
	{
	}
}
