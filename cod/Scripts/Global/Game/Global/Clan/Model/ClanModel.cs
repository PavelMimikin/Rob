using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Game.Global.Chat;
using Models.Data;
using Models.Data.Chat;
using Models.Data.Clan;
using Models.Models.ClanBattleBetProcess;
using Models.Models.ClanConquestItemsReward;
using Models.Models.ExpiringResource;
using Models.Models.OwnedClanConquestItemsModel;
using Models.Models.RegionUserClan;
using Models.References.Clan;
using Models.References.ClanBattle;
using Models.References.Realm;
using Models.Utils.Collections;

namespace Game.Global.Clan.Model
{
	public class ClanModel
	{
		public readonly ReadOnlyDictionaryNonAlloc<ProtectionContext, ClanBattleBetModel> BattleBets;

		public readonly ReadOnlyDictionaryNonAlloc<ProtectionContext, ClanBattleAppointmentModel> BattleAppointments;

		public readonly ReadOnlyDictionaryNonAlloc<ClanConquestObjectTypeDescription, ClanBattleAppointmentModel> BusinessAppointments;

		public readonly ReadOnlyDictionaryNonAlloc<SectorDescription, ClanBattleAppointmentModel> SectorAppointments;

		private readonly ClanData _clanData;

		private readonly IPrimitiveData<long> _regionTsOffset;

		private readonly IPrimitiveData<bool> _isClanDataActual;

		private readonly IPrimitiveData<long> _availableForJoinClansListUpdateTs;

		private readonly IPrimitiveData<int> _coinData;

		private readonly IPrimitiveData<ClanLogSlotDescription> _lastLogSlot;

		private readonly ClanBattleBetProcessModel<ClanConquestObjectTypeDescription> _betProcessModel;

		public readonly RegionUserClanModel RegionUserClanModel;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CClanSearchExpiringResourceModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CChangeStartOffsetIndexExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CClanBattleBetExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<ClanMemberSlotDescription, ClanMemberModel> _003CMembers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Dictionary<int, ClanRequestModel> _003CRequests_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<ClanInviteSlotDescription, ClanInviteModel> _003CInvites_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<UserClanRequestSlotDescription, UserClanRequestModel> _003CUserClanRequests_003Ek__BackingField;

		public string AddingClanBattleBetError;

		public string RemovingClanBattleBetError;

		[CompilerGenerated]
		private readonly Dictionary<long, ClanMemberModel> _003CActualClanMemberModels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedClanConquestItemsModel<ClanConquestObjectTypeDescription> _003COwnedClanConquestObjects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedClanConquestItemsModel<SectorDescription> _003COwnedClanConquestSectors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Dictionary<ClanLogSlotDescription, ClanLogModel> _003CLogs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanConquestItemsRewardModel _003CClanConquestItemsRewardModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SystemChatMessageSource _003CClanLogsSource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<ClanBattleAppointmentModel> _003CChatPostedAppointments_003Ek__BackingField;

		public long RegionTsOffset
		{
			get
			{
				return 0L;
			}
		}

		public ExpiringResourceModel ClanSearchExpiringResourceModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanSearchExpiringResourceModel_003Ek__BackingField;
			}
		}

		public ExpiringResourceModel ChangeStartOffsetIndexExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeStartOffsetIndexExpiringResource_003Ek__BackingField;
			}
		}

		public ExpiringResourceModel ClanBattleBetExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleBetExpiringResource_003Ek__BackingField;
			}
		}

		public ReadOnlyDictionaryNonAlloc<ClanMemberSlotDescription, ClanMemberModel> Members
		{
			[CompilerGenerated]
			get
			{
				return _003CMembers_003Ek__BackingField;
			}
		}

		public Dictionary<int, ClanRequestModel> Requests
		{
			[CompilerGenerated]
			get
			{
				return _003CRequests_003Ek__BackingField;
			}
		}

		public ReadOnlyDictionaryNonAlloc<ClanInviteSlotDescription, ClanInviteModel> Invites
		{
			[CompilerGenerated]
			get
			{
				return _003CInvites_003Ek__BackingField;
			}
		}

		public ReadOnlyDictionaryNonAlloc<UserClanRequestSlotDescription, UserClanRequestModel> UserClanRequests
		{
			[CompilerGenerated]
			get
			{
				return _003CUserClanRequests_003Ek__BackingField;
			}
		}

		public bool HasClan
		{
			get
			{
				return false;
			}
		}

		public string ClanId
		{
			get
			{
				return null;
			}
		}

		public string Name
		{
			get
			{
				return null;
			}
		}

		public string Tag
		{
			get
			{
				return null;
			}
		}

		public bool IsAddingClanBattleBet
		{
			get
			{
				return false;
			}
		}

		public bool IsRemovingClanBattleBet
		{
			get
			{
				return false;
			}
		}

		public string Description
		{
			get
			{
				return null;
			}
		}

		public string Announcement
		{
			get
			{
				return null;
			}
		}

		public ClanEnterTypeDescription EnterType
		{
			get
			{
				return null;
			}
		}

		public ClanLanguageDescription Language
		{
			get
			{
				return null;
			}
		}

		public ClanEmblemDescription Emblem
		{
			get
			{
				return null;
			}
		}

		public long CreateClanCooldownTs
		{
			get
			{
				return 0L;
			}
		}

		public long JoinClanCooldownTs
		{
			get
			{
				return 0L;
			}
		}

		public long AvailableForJoinClansListUpdateTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsRequestingClan
		{
			get
			{
				return false;
			}
		}

		public int Coins
		{
			get
			{
				return 0;
			}
		}

		public ClanMemberModel PlayerAsClanMember { get; set; }

		public ClanMemberModel ClanLeader { get; set; }

		public Dictionary<long, ClanMemberModel> ActualClanMemberModels
		{
			[CompilerGenerated]
			get
			{
				return _003CActualClanMemberModels_003Ek__BackingField;
			}
		}

		public IOwnedClanConquestItemsModel<ClanConquestObjectTypeDescription> OwnedClanConquestObjects
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedClanConquestObjects_003Ek__BackingField;
			}
		}

		public IOwnedClanConquestItemsModel<SectorDescription> OwnedClanConquestSectors
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedClanConquestSectors_003Ek__BackingField;
			}
		}

		public ClanLogSlotDescription LastLogSlot
		{
			get
			{
				return null;
			}
		}

		public Dictionary<ClanLogSlotDescription, ClanLogModel> Logs
		{
			[CompilerGenerated]
			get
			{
				return _003CLogs_003Ek__BackingField;
			}
		}

		public long ChangeEmblemCooldownEndTs
		{
			get
			{
				return 0L;
			}
		}

		public bool CanPerformClanActions
		{
			get
			{
				return false;
			}
		}

		public bool CanPerformNotInClanActions
		{
			get
			{
				return false;
			}
		}

		public ClanConquestItemsRewardModel ClanConquestItemsRewardModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanConquestItemsRewardModel_003Ek__BackingField;
			}
		}

		public ChatMessagesData ChatData
		{
			get
			{
				return null;
			}
		}

		public SystemChatMessageSource ClanLogsSource
		{
			[CompilerGenerated]
			get
			{
				return _003CClanLogsSource_003Ek__BackingField;
			}
		}

		public HashSet<ClanBattleAppointmentModel> ChatPostedAppointments
		{
			[CompilerGenerated]
			get
			{
				return _003CChatPostedAppointments_003Ek__BackingField;
			}
		}

		public ClanModel(RegionUserClientData regionUserData)
		{
		}

		public bool IsAnyAppointmentWithPreparePhase(long now)
		{
			return false;
		}

		public int CalculateCashAmount()
		{
			return 0;
		}

		public bool HasMember(long publicId)
		{
			return false;
		}
	}
}
