using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Data.Set;
using Models.Data.Achievement;
using Models.Data.BattlePass;
using Models.Data.Clan;
using Models.Data.Mail;
using Models.Data.Realm;
using Models.Data.Transaction;
using Models.Data.Vehicle;
using Models.Models.Realm;
using Models.References;
using Models.References.Clan;
using Models.References.Realm;
using Models.References.ShopPack;

namespace Models.Data;

public class RegionUserCommonPartData : CompositeData
{
	public IPrimitiveData<bool> IsInRegion { get; }

	public IPrimitiveData<bool> IsLeavingRegion { get; }

	public IPrimitiveData<bool> IsJoiningRealm { get; }

	public IPrimitiveData<int> RealmId { get; }

	public IPrimitiveData<LeaveRealmReasonDescription> LeaveRealmReason { get; }

	public RealmNameData RealmName { get; }

	public IPrimitiveData<long> RealmStartTs { get; }

	public IPrimitiveData<RealmVersion> RealmVersion { get; }

	public IPrimitiveData<bool> IsInPrison { get; }

	public IPrimitiveData<int> CryptoCoins { get; }

	public IPrimitiveData<int> Coins { get; }

	public IPrimitiveData<bool> BankAccount { get; }

	public CustomizationData Customization { get; }

	public OwnedCharacterSkinsData OwnedCharacterSkins { get; }

	public PlayerVehiclesData Vehicles { get; }

	public PrimitiveData<long> SuicideTs { get; }

	public IPrimitiveData<SectorDescription> SelfSector { get; }

	public IPrimitiveData<SettlementDescription> SelfSettlement { get; }

	public IPrimitiveData<PlotSlotDescription> PlotSlot { get; }

	public IPrimitiveData<UserTargetBattleDescription> TargetBattle { get; }

	public IPrimitiveData<bool> IsCreatingClan { get; }

	public IPrimitiveData<ClanJoinTypeDescription> ClanJoinType { get; }

	public IPrimitiveData<bool> IsLeavingClan { get; }

	public RegionUserClanData UserClan { get; }

	public ReferenceMapData<UserClanRequestSlotDescription, RegionUserClanRequestData> ClanRequests { get; }

	public IPrimitiveData<long> MovePlotToAnotherSettlementCooldownEndTs { get; }

	public IPrimitiveData<long> CreateClanCooldownTs { get; }

	public IPrimitiveData<long> JoinClanCooldownTs { get; }

	public IPrimitiveData<bool> ChangePlotAddressIsActive { get; }

	public IPrimitiveData<SectorDescription> ChangePlotAddressSector { get; }

	public IPrimitiveData<SettlementDescription> ChangePlotAddressSettlement { get; }

	public IPrimitiveData<int> ChangePlotAddressSpotIndex { get; }

	public IPrimitiveData<SectorDescription> BuyingSettlementSector { get; }

	public IPrimitiveData<SettlementDescription> BuyingSettlement { get; }

	public IPrimitiveData<string> BuyingSettlementName { get; }

	public DictionaryData<int, OwnedSettlementData> OwnedSettlements { get; }

	public EmotionsData Emotions { get; }

	public WeaponSkinsData WeaponSkins { get; }

	public TattoosData TattoosData { get; }

	public IPrimitiveData<int> ImprisonmentYears { get; }

	public IPrimitiveData<int> ClaimedImprisonmentYears { get; }

	public IPrimitiveData<int> BeforePrisonRealmId { get; }

	public RealmNameData BeforePrisonRealmName { get; }

	public IPrimitiveData<bool> IsRealmSessionConvertedToYears { get; }

	public IPrimitiveData<TutorialStepDescription> TutorialStep { get; }

	public IPrimitiveData<bool> IsDebtPaid { get; }

	public IPrimitiveData<bool> IsDebtImprisonmentYearsBonusUsed { get; }

	public IPrimitiveData<long> PlotRaidLockEndTs { get; }

	public IPrimitiveData<string> EOSProductUserId { get; }

	public ISetData<ReliableNotificationDescription> ReliableNotifications { get; }

	public SetData<ShopPackDescription> ShopPacks { get; }

	public IPrimitiveData<long> VipEndTs { get; }

	public MailboxData Mailbox { get; }

	public AchievementsData Achievements { get; }

	public UsedTransactionsData UsedTransactions { get; }

	public BattlePassPointsData BattlePassPoints { get; }

	public BattlePassesData BattlePasses { get; }
}
