using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.ReferenceMap;
using Game.Global.Chat;
using Models.Data.Chat;
using Models.Data.Party;
using Models.References;
using Models.References.Location;
using Models.References.Party;
using Models.References.Realm;

namespace Game.Global.Party
{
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

		[CompilerGenerated]
		private readonly PartyVehiclesModel _003CVehicles_003Ek__BackingField;

		public bool IsPlayerJoinPartyChatNotificationDuringThisSession;

		public bool IsRequesting
		{
			get
			{
				return false;
			}
		}

		public bool IsPlayerLeader
		{
			get
			{
				return false;
			}
		}

		public bool HasParty { get; set; }

		public bool IsSoloInParty
		{
			get
			{
				return false;
			}
		}

		public bool IsPartyFull
		{
			get
			{
				return false;
			}
		}

		public bool IsReadyCheck
		{
			get
			{
				return false;
			}
		}

		public bool IsPartyEnter
		{
			get
			{
				return false;
			}
		}

		public long ReadyCheckEndTs
		{
			get
			{
				return 0L;
			}
		}

		public string ReadyCheckInitiatorNickname
		{
			get
			{
				return null;
			}
		}

		public LocationDescription PartyEnterLocation
		{
			get
			{
				return null;
			}
		}

		public SettlementDescription SettlementDescription
		{
			get
			{
				return null;
			}
		}

		public SectorDescription SectorDescription
		{
			get
			{
				return null;
			}
		}

		public BattleModeDescription BattleMode
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<PartyInviteSlotDescription, PartyInviteModel> PartyInviteModels
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<PartyInviteSlotDescription, PartyIncomingInviteModel> PartyIncomingInviteModels
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<PartyMemberSlotDescription, PartyMemberModel> PartyMemberModels
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<long, PartyInviteModel> ActualPartyInviteModels
		{
			get
			{
				return null;
			}
		}

		public Dictionary<long, PartyMemberModel> ActualPartyMemberModels
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyList<long> ActualMembersAddedOrderList
		{
			get
			{
				return null;
			}
		}

		public bool IsInParty
		{
			get
			{
				return false;
			}
		}

		public bool IsAllMembersInRealm { get; set; }

		public bool IsAllMembersNotInRealm { get; set; }

		public int MembersInLocationCount { get; set; }

		public PartyMemberModel PlayerPartyModel { get; set; }

		public long BecomeRobberReadyCheckEndTs { get; private set; }

		public long BecomeRobberReadyCheckEntityId { get; private set; }

		public long CopRecruitingReadyCheckEndTs { get; private set; }

		public PartyVehiclesModel Vehicles
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicles_003Ek__BackingField;
			}
		}

		public ReferenceMapData<PartyMemberSlotDescription, PartyMemberData> PartyMembers
		{
			get
			{
				return null;
			}
		}

		public IEnumerable<PartyMemberData> PartyMembersData
		{
			get
			{
				return null;
			}
		}

		public SystemChatMessageSource PartyLogsSource { get; private set; }

		public ChatMessagesData ChatData
		{
			get
			{
				return null;
			}
		}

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
}
