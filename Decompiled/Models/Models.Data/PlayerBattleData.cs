using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Data.Set;
using Models.Data.Achievement;
using Models.Data.BattlePass;
using Models.Data.Mail;
using Models.Data.Settlement;
using Models.Data.Transaction;
using Models.Data.Vehicle;
using Models.Data.WantedPoints;
using Models.Models.CarUpgradesHolderModel;
using Models.Models.LocationBounds;
using Models.References;
using Models.References.Builder;
using Models.References.Character;
using Models.References.Collection;
using Models.References.Cop;
using Models.References.Inventory;
using Models.References.Party;
using Models.References.Prison;
using Models.References.Realm;
using Models.References.ShopPack;
using Models.References.Vehicle;

namespace Models.Data;

public class PlayerBattleData : CompositeData
{
	public IPrimitiveData<int> LastKillTickIndex { get; }

	public IPrimitiveData<PartyReadyCheckStatusDescription> ReadyCheckStatus { get; }

	public IPrimitiveData<string> CopName { get; }

	public IPrimitiveData<string> CopClanTag { get; }

	public IPrimitiveData<long> CopPublicId { get; }

	public PlayerVehiclesData Vehicles { get; }

	public IPrimitiveData<int> LastKnockoutTickIndex { get; }

	public IPrimitiveData<bool> HasMark { get; }

	public IPrimitiveData<float> MarkX { get; }

	public IPrimitiveData<float> MarkY { get; }

	public IPrimitiveData<float> MarkZ { get; }

	public IPrimitiveData<long> LastSpawnVehicleTs { get; }

	public IPrimitiveData<float> PingMarkX { get; }

	public IPrimitiveData<float> PingMarkY { get; }

	public IPrimitiveData<float> PingMarkZ { get; }

	public IPrimitiveData<long> PingMarkTs { get; }

	public IPrimitiveData<PingMarkTypeDescription> PingMarkType { get; }

	public ReferenceMapData<CollectionTableSlotDescription, CollectionTableSlotData> SettlementCollectionSlots { get; }

	public IPrimitiveData<long> SuicideTs { get; }

	public IPrimitiveData<int> CryptoCoins { get; }

	public IPrimitiveData<int> Coins { get; }

	public IPrimitiveData<bool> BankAccount { get; }

	public IPrimitiveData<bool> IsVehicleTrunkEmpty { get; }

	public IPrimitiveData<bool> IsCarUpgradesEmpty { get; }

	public IPrimitiveData<QuickSlotDescription> SelectedWeaponQuickSlot { get; }

	public IPrimitiveData<long> DeathTs { get; }

	public IPrimitiveData<string> KillerName { get; }

	public IPrimitiveData<long> KillerPublicId { get; }

	public IPrimitiveData<string> KillerClanTag { get; }

	public IPrimitiveData<DeathReasonDescription> DeathReason { get; }

	public IPrimitiveData<long> MovePlotCooldownEndTs { get; }

	public IPrimitiveData<VehicleTypeDescription> VehicleType { get; }

	public IPrimitiveData<int> VehicleX { get; }

	public IPrimitiveData<int> VehicleZ { get; }

	public IPrimitiveData<bool> IsChangingSpot { get; }

	public IPrimitiveData<PlotGradeDescription> PlotGrade { get; }

	public IPrimitiveData<long> GetLocationClanConquestObjectsCooldownEndTs { get; }

	public EmotionsData Emotions { get; }

	public WeaponSkinsData WeaponSkins { get; }

	public SetData<ShopPackDescription> ShopPacks { get; }

	public OwnedCharacterSkinsData OwnedCharacterSkins { get; }

	public IPrimitiveData<long> ChangePlotVehicleRequestTs { get; }

	public IPrimitiveData<int> ChangePlotVehicleRequestAmount { get; }

	public IPrimitiveData<long> SendMessageInChatExpiringResourceTs { get; }

	public IPrimitiveData<int> SendMessageInChatExpiringResourceAmount { get; }

	public IPrimitiveData<long> GetLockedVendorTreeNodesPriceItemsCountExpiringResourceTs { get; }

	public IPrimitiveData<int> GetLockedVendorTreeNodesPriceItemsCountExpiringResourceAmount { get; }

	public IPrimitiveData<long> GetCashItemCountExpiringResourceTs { get; }

	public IPrimitiveData<int> GetCashItemCountExpiringResourceAmount { get; }

	public IPrimitiveData<long> RespawnCooldownEndTs { get; }

	public TattoosData Tattoos { get; }

	public CrimesData Crimes { get; }

	public IPrimitiveData<int> ImprisonmentYears { get; }

	public IPrimitiveData<int> ClaimedImprisonmentYears { get; }

	public IPrimitiveData<PrisonEnterTypeDescription> PrisonEnterType { get; }

	public RealmAssetsValuesData RealmAssetsValues { get; }

	public PrimitiveData<bool> IsRealmSessionConvertedToYears { get; }

	public IPrimitiveData<int> BeforePrisonRealmId { get; }

	public IPrimitiveData<int> BeforePrisonRealmImprisonmentYears { get; }

	public ImprisonmentYearsDailyLimitData ImprisonmentYearsDailyLimit { get; }

	public IPrimitiveData<TutorialStepDescription> TutorialStep { get; }

	public IPrimitiveData<long> TutorialLastStepTs { get; }

	public IPrimitiveData<int> UpgradesHolderCarEntityId { get; }

	public IPrimitiveData<CarUpgradesHolderTypeDescription> CarUpgradesHolderType { get; }

	public IPrimitiveData<long> PersonalDisconnectTs { get; }

	public IPrimitiveData<SectorDescription> SelfSector { get; }

	public FirstAidCabinetPlayerData FirstAidCabinets { get; }

	public IPrimitiveData<int> CopSalary { get; }

	public IPrimitiveData<long> HoldingCellReleaseTs { get; }

	public IPrimitiveData<int> RobberAuthorityPoints { get; }

	public CharacterSpawnedVehicleData SpawnedVehicleData { get; }

	public PrimitiveData<bool> IsCopRewardBoxEmpty { get; }

	public PrimitiveData<int> CopRewardBoxEntityId { get; }

	public IPrimitiveData<CopPresetDescription> CopPreset { get; }

	public IReferenceMapData<PoliceBadgeDescription, IPrimitiveData<int>> BackupInventoryPoliceBadges { get; }

	public WantedPointsData WantedPoints { get; }

	public IPrimitiveData<long> CopCryBuffEndTs { get; }

	public IPrimitiveData<long> CopSirenBuffEndTs { get; }

	public IPrimitiveData<long> CopReinforcementBuffEndTs { get; }

	public IPrimitiveData<bool> EOSIsRequesting { get; }

	public IPrimitiveData<long> EOSUpdateRoomTokenCooldownEndTs { get; }

	public IPrimitiveData<string> EOSClientBaseUrl { get; }

	public IPrimitiveData<string> EOSRoomToken { get; }

	public UnlockedVendorTreeNodesData UnlockedVendorTreeNodes { get; }

	public CharacterLaunderingData CharacterLaundering { get; }

	public CashAmountData RouletteReward { get; }

	public PrimitiveData<int> PersonalRepositoryEntityId { get; }

	public PrimitiveData<int> PoliceBadgeRepositoryEntityId { get; }

	public IReferenceMapData<PoliceBadgeDescription, IPrimitiveData<int>> PoliceBadgeRepositoryAmounts { get; }

	public CurrencyExchangeExpiringResourceData CurrencyExchangeExpiringResource { get; }

	public IPrimitiveData<long> VipEndTs { get; }

	public MailboxData Mailbox { get; }

	public IPrimitiveData<long> MailboxLastChangeTs { get; }

	public IPrimitiveData<long> CopRecruitingReadyCheckEndTs { get; }

	public AchievementsData Achievements { get; }

	public PrimitiveData<bool> IsDebtPaid { get; }

	public PrimitiveData<bool> IsDebtImprisonmentYearsBonusUsed { get; }

	public UsedTransactionsData UsedTransactions { get; }

	public BattlePassPointsData BattlePassPoints { get; }

	public BattlePassesData BattlePasses { get; }

	public PlayerBattleData(LocationBoundsModel locationBoundsModel)
	{
	}
}
