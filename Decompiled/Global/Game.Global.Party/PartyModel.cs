using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Game.Global.Chat;
using Models.Data.Chat;
using Models.Data.Party;
using Models.References;
using Models.References.Location;
using Models.References.Party;
using Models.References.Realm;

namespace Game.Global.Party;

public class PartyModel
{
	private readonly PartyData _partyData;

	private readonly Dictionary<PartyInviteSlotDescription, PartyInviteModel> _partyInviteModels;

	private readonly Dictionary<PartyInviteSlotDescription, PartyIncomingInviteModel> _partyIncomingInviteModels;

	private readonly Dictionary<PartyMemberSlotDescription, PartyMemberModel> _partyMemberModels;

	private readonly Dictionary<long, PartyInviteModel> _actualPartyInviteModels;

	private readonly Dictionary<long, PartyMemberModel> _actualPartyMemberModels;

	private readonly List<long> _actualMembersAddedOrderList;

	private readonly List<long> _removedMembers;

	private readonly IEnumerable<PartyMemberData> _emptyPartyMembers;

	private readonly RegionUserPartyData _regionUserPartyData;

	public bool IsPlayerJoinPartyChatNotificationDuringThisSession;

	public bool IsRequesting => false;

	public bool IsPlayerLeader => false;

	public bool HasParty { get; set; }

	public bool IsSoloInParty => false;

	public bool IsPartyFull => false;

	public bool IsReadyCheck => false;

	public bool IsPartyEnter => false;

	public long ReadyCheckEndTs => 0L;

	public string ReadyCheckInitiatorNickname => null;

	public LocationDescription PartyEnterLocation => null;

	public SettlementDescription SettlementDescription => null;

	public SectorDescription SectorDescription => null;

	public BattleModeDescription BattleMode => null;

	public IReadOnlyDictionary<PartyInviteSlotDescription, PartyInviteModel> PartyInviteModels => null;

	public IReadOnlyDictionary<PartyInviteSlotDescription, PartyIncomingInviteModel> PartyIncomingInviteModels => null;

	public IReadOnlyDictionary<PartyMemberSlotDescription, PartyMemberModel> PartyMemberModels => null;

	public IReadOnlyDictionary<long, PartyInviteModel> ActualPartyInviteModels => null;

	public Dictionary<long, PartyMemberModel> ActualPartyMemberModels => null;

	public IReadOnlyList<long> ActualMembersAddedOrderList => null;

	public bool IsInParty => false;

	public bool IsAllMembersInRealm { get; set; }

	public bool IsAllMembersNotInRealm { get; set; }

	public int MembersInLocationCount { get; set; }

	public PartyMemberModel PlayerPartyModel { get; set; }

	public long BecomeRobberReadyCheckEndTs { get; private set; }

	public long BecomeRobberReadyCheckEntityId { get; private set; }

	public long CopRecruitingReadyCheckEndTs { get; private set; }

	public PartyVehiclesModel Vehicles { get; }

	public ReferenceMapData<PartyMemberSlotDescription, PartyMemberData> PartyMembers => null;

	public IEnumerable<PartyMemberData> PartyMembersData => null;

	public SystemChatMessageSource PartyLogsSource { get; private set; }

	public ChatMessagesData ChatData => null;

	public PartyModel(PartyData partyData, RegionUserPartyData regionUserPartyData)
	{
	}

	public void ClearActualModelDictionaries()
	{
	}

	public void AddActualInviteModel(PartyInviteModel inviteModel)
	{
	}

	public void AddActualMemberModel(PartyMemberModel memberModel)
	{
	}

	public void SetBecomeRobberReadyCheckEndTs(long endTs, int entityId)
	{
	}

	public void SetCopRecruitingReadyCheckEndTs(long endTs)
	{
	}

	public void SetPlayerPartyData(PlayerPartyData playerPartyData)
	{
	}

	public int GetDisplayIndexOfPartyMember(long publicId)
	{
		return 0;
	}

	public bool IsPartyMember(long publicId)
	{
		return false;
	}

	public bool IsTeammate(int entityId)
	{
		return false;
	}

	public void UpdateCurrentPartyOrder()
	{
	}
}
