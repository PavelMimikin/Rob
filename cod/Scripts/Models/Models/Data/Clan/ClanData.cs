using System.Runtime.CompilerServices;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Chat;
using Models.Data.Options;
using Models.Models.Realm;
using Models.References.Clan;
using Models.References.ClanBattle;
using Models.References.Realm;
using Models.Utils.Data.Option;

namespace Models.Data.Clan
{
	public class ClanData : OptionCompositeData<RoomDataOption>
	{
		[CompilerGenerated]
		private readonly MigrationVersionData _003CMigrationVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CRealmId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CRealmStartTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<RealmVersion> _003CRealmVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<ClanMemberSlotDescription, ClanMemberData> _003CMembers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanMemberSlotDescription> _003CLeaderSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanEnterTypeDescription> _003CEnterType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanLanguageDescription> _003CLanguage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanEmblemDescription> _003CEmblem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsRemoving_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, ClanRequestData> _003CRequests_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, PrivateIdData> _003CRequestOwners_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CAnnouncement_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, IPrimitiveData<string>> _003CJoinConfirmations_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, IPrimitiveData<string>> _003CLeaveConfirmations_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<ClanConquestObjectTypeDescription, ClanBattleBetData> _003CObjectsClanBattleBets_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<ClanConquestObjectTypeDescription, ClanBattleAppointmentData> _003CObjectsClanBattleAppointments_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<ClanConquestObjectTypeDescription, IPrimitiveData<int>> _003COwnedClanConquestObjects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCoins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<ClanLogSlotDescription, ByteArrayData> _003CLogs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanLogSlotDescription> _003CLastLogsSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleBetProcessData _003CClanBattleBetProcess_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanConquestObjectTypeDescription> _003CChangeStartOffsetIndexObject_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SectorDescription> _003CChangeStartOffsetIndexSector_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CChangeStartOffsetIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CClanBattleBetExpiringResourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CClanBattleBetExpiringResourceAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CChangeStartOffsetIndexExpiringResourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CChangeStartOffsetIndexExpiringResourceAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<SectorDescription, ClanBattleBetData> _003CSectorsClanBattleBets_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<SectorDescription, ClanBattleAppointmentData> _003CSectorsClanBattleAppointments_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<SectorDescription, OwnedClanConquestSectorData> _003COwnedClanConquestSectors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CChangeEmblemCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsChangingEmblem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CConquestItemsTakeRewardsCooldownStartTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChatMessagesData _003CChat_003Ek__BackingField;

		public MigrationVersionData MigrationVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CMigrationVersion_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Tag
		{
			[CompilerGenerated]
			get
			{
				return _003CTag_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> RealmId
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> RealmStartTs
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmStartTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<RealmVersion> RealmVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmVersion_003Ek__BackingField;
			}
		}

		public ReferenceMapData<ClanMemberSlotDescription, ClanMemberData> Members
		{
			[CompilerGenerated]
			get
			{
				return _003CMembers_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanMemberSlotDescription> LeaderSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CLeaderSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanEnterTypeDescription> EnterType
		{
			[CompilerGenerated]
			get
			{
				return _003CEnterType_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanLanguageDescription> Language
		{
			[CompilerGenerated]
			get
			{
				return _003CLanguage_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanEmblemDescription> Emblem
		{
			[CompilerGenerated]
			get
			{
				return _003CEmblem_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsRemoving
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRemoving_003Ek__BackingField;
			}
		}

		public DictionaryData<int, ClanRequestData> Requests
		{
			[CompilerGenerated]
			get
			{
				return _003CRequests_003Ek__BackingField;
			}
		}

		public DictionaryData<int, PrivateIdData> RequestOwners
		{
			[CompilerGenerated]
			get
			{
				return _003CRequestOwners_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Announcement
		{
			[CompilerGenerated]
			get
			{
				return _003CAnnouncement_003Ek__BackingField;
			}
		}

		public DictionaryData<int, IPrimitiveData<string>> JoinConfirmations
		{
			[CompilerGenerated]
			get
			{
				return _003CJoinConfirmations_003Ek__BackingField;
			}
		}

		public DictionaryData<int, IPrimitiveData<string>> LeaveConfirmations
		{
			[CompilerGenerated]
			get
			{
				return _003CLeaveConfirmations_003Ek__BackingField;
			}
		}

		public ReferenceMapData<ClanConquestObjectTypeDescription, ClanBattleBetData> ObjectsClanBattleBets
		{
			[CompilerGenerated]
			get
			{
				return _003CObjectsClanBattleBets_003Ek__BackingField;
			}
		}

		public ReferenceMapData<ClanConquestObjectTypeDescription, ClanBattleAppointmentData> ObjectsClanBattleAppointments
		{
			[CompilerGenerated]
			get
			{
				return _003CObjectsClanBattleAppointments_003Ek__BackingField;
			}
		}

		public DictionaryData<ClanConquestObjectTypeDescription, IPrimitiveData<int>> OwnedClanConquestObjects
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedClanConquestObjects_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Coins
		{
			[CompilerGenerated]
			get
			{
				return _003CCoins_003Ek__BackingField;
			}
		}

		public ReferenceMapData<ClanLogSlotDescription, ByteArrayData> Logs
		{
			[CompilerGenerated]
			get
			{
				return _003CLogs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanLogSlotDescription> LastLogsSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CLastLogsSlot_003Ek__BackingField;
			}
		}

		public ClanBattleBetProcessData ClanBattleBetProcess
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleBetProcess_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanConquestObjectTypeDescription> ChangeStartOffsetIndexObject
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeStartOffsetIndexObject_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SectorDescription> ChangeStartOffsetIndexSector
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeStartOffsetIndexSector_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ChangeStartOffsetIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeStartOffsetIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ClanBattleBetExpiringResourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleBetExpiringResourceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ClanBattleBetExpiringResourceAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleBetExpiringResourceAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ChangeStartOffsetIndexExpiringResourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeStartOffsetIndexExpiringResourceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ChangeStartOffsetIndexExpiringResourceAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeStartOffsetIndexExpiringResourceAmount_003Ek__BackingField;
			}
		}

		public ReferenceMapData<SectorDescription, ClanBattleBetData> SectorsClanBattleBets
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorsClanBattleBets_003Ek__BackingField;
			}
		}

		public ReferenceMapData<SectorDescription, ClanBattleAppointmentData> SectorsClanBattleAppointments
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorsClanBattleAppointments_003Ek__BackingField;
			}
		}

		public DictionaryData<SectorDescription, OwnedClanConquestSectorData> OwnedClanConquestSectors
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedClanConquestSectors_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ChangeEmblemCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeEmblemCooldownEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsChangingEmblem
		{
			[CompilerGenerated]
			get
			{
				return _003CIsChangingEmblem_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ConquestItemsTakeRewardsCooldownStartTs
		{
			[CompilerGenerated]
			get
			{
				return _003CConquestItemsTakeRewardsCooldownStartTs_003Ek__BackingField;
			}
		}

		public ChatMessagesData Chat
		{
			[CompilerGenerated]
			get
			{
				return _003CChat_003Ek__BackingField;
			}
		}

		public ClanData()
		{
		}

		public ClanData(ClanData data, RoomDataOption option)
		{
		}
	}
}
