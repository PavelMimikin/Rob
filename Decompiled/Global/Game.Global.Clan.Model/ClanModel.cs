using System.Collections.Generic;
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

namespace Game.Global.Clan.Model;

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

	public string AddingClanBattleBetError;

	public string RemovingClanBattleBetError;

	public long RegionTsOffset => 0L;

	public ExpiringResourceModel ClanSearchExpiringResourceModel { get; }

	public ExpiringResourceModel ChangeStartOffsetIndexExpiringResource { get; }

	public ExpiringResourceModel ClanBattleBetExpiringResource { get; }

	public ReadOnlyDictionaryNonAlloc<ClanMemberSlotDescription, ClanMemberModel> Members { get; }

	public Dictionary<int, ClanRequestModel> Requests { get; }

	public ReadOnlyDictionaryNonAlloc<ClanInviteSlotDescription, ClanInviteModel> Invites { get; }

	public ReadOnlyDictionaryNonAlloc<UserClanRequestSlotDescription, UserClanRequestModel> UserClanRequests { get; }

	public bool HasClan => false;

	public string ClanId => null;

	public string Name => null;

	public string Tag => null;

	public bool IsAddingClanBattleBet => false;

	public bool IsRemovingClanBattleBet => false;

	public string Description => null;

	public string Announcement => null;

	public ClanEnterTypeDescription EnterType => null;

	public ClanLanguageDescription Language => null;

	public ClanEmblemDescription Emblem => null;

	public long CreateClanCooldownTs => 0L;

	public long JoinClanCooldownTs => 0L;

	public long AvailableForJoinClansListUpdateTs => 0L;

	public bool IsRequestingClan => false;

	public int Coins => 0;

	public ClanMemberModel PlayerAsClanMember { get; set; }

	public ClanMemberModel ClanLeader { get; set; }

	public Dictionary<long, ClanMemberModel> ActualClanMemberModels { get; }

	public IOwnedClanConquestItemsModel<ClanConquestObjectTypeDescription> OwnedClanConquestObjects { get; }

	public IOwnedClanConquestItemsModel<SectorDescription> OwnedClanConquestSectors { get; }

	public ClanLogSlotDescription LastLogSlot => null;

	public Dictionary<ClanLogSlotDescription, ClanLogModel> Logs { get; }

	public long ChangeEmblemCooldownEndTs => 0L;

	public bool CanPerformClanActions => false;

	public bool CanPerformNotInClanActions => false;

	public ClanConquestItemsRewardModel ClanConquestItemsRewardModel { get; }

	public ChatMessagesData ChatData => null;

	public SystemChatMessageSource ClanLogsSource { get; }

	public HashSet<ClanBattleAppointmentModel> ChatPostedAppointments { get; }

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
