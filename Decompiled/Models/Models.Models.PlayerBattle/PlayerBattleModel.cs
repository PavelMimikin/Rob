using Models.Data;
using Models.Data.Vehicle;
using Models.Models.Achievement;
using Models.Models.Arrest;
using Models.Models.ArrestingCop;
using Models.Models.BackupInventoryPoliceBadges;
using Models.Models.BattleCharacterHoldingCell;
using Models.Models.BattleCharacterLocationVehicle;
using Models.Models.BattleCharacterPoliceCarBreachState;
using Models.Models.BattleEOS;
using Models.Models.BattlePass;
using Models.Models.CarUpgradesHolderModel;
using Models.Models.CharacterDeath;
using Models.Models.CharacterLaundering;
using Models.Models.CharacterSpawnedVehicle;
using Models.Models.Coins;
using Models.Models.Crimes;
using Models.Models.EmotionSlots;
using Models.Models.ExpiringResource;
using Models.Models.GatherSettlementCollections;
using Models.Models.ImprisonmentYears;
using Models.Models.InventoryBackup;
using Models.Models.LastRoleChangeData;
using Models.Models.LaunderingRules;
using Models.Models.Mail;
using Models.Models.OwnedItemsModel;
using Models.Models.PartyVehicleExit;
using Models.Models.PlayerFirstAidCabinet;
using Models.Models.PlayerMapMark;
using Models.Models.PlayerPingMark;
using Models.Models.PlayerVehicles;
using Models.Models.PoliceBadgeRepository;
using Models.Models.PrimitiveModel;
using Models.Models.ReadyCheck;
using Models.Models.RealmAssetsValues;
using Models.Models.RobberAuthority;
using Models.Models.RoleDeathStreaks;
using Models.Models.Roulette;
using Models.Models.ShopPacks;
using Models.Models.Tattoos;
using Models.Models.UnlockedVendorTreeNodes;
using Models.Models.UsedTransactions;
using Models.Models.VehicleMapTransform;
using Models.Models.Vip;
using Models.Models.WeaponSkins;
using Models.References;
using Models.References.Character;
using Models.References.Character.Customizer;
using Models.References.Cop;
using Models.References.Emotion;
using Models.References.Inventory;
using Models.References.Party;
using Models.References.Prison;
using Models.References.Realm;
using Models.References.ShopPack;
using Models.References.Weapon;
using Models.Utils.Collections.EventsSet;

namespace Models.Models.PlayerBattle;

public class PlayerBattleModel
{
	public PlayerBattleData Data { get; }

	public IPrimitiveModel<PartyReadyCheckStatusDescription> ReadyCheckStatusModel { get; }

	public PlayerVehiclesModel Vehicles { get; }

	public IPrimitiveModel<int> LastKnockoutTickIndex { get; }

	public IPrimitiveModel<int> LastKillTickIndex { get; }

	public PlayerMapMarkModel MapMarkModel { get; }

	public PlayerVehiclesData VehiclesData { get; }

	public IPrimitiveModel<long> LastSpawnVehicleTs { get; }

	public PlayerPingMarkModel PingMarkModel { get; }

	public GatherSettlementCollectionsModel GatherSettlementCollectionsModel { get; }

	public IPrimitiveModel<bool> IsVehicleTrunkEmpty { get; }

	public IPrimitiveModel<bool> IsCarUpgradesEmpty { get; }

	public IPrimitiveModel<long> SuicideTs { get; }

	public IPrimitiveModel<QuickSlotDescription> SelectedWeaponQuickSlotModel { get; }

	public CoinsModel CryptoCoinsModel { get; }

	public CoinsModel CoinsModel { get; }

	public CoinsAccessModel CoinsAccessModel { get; }

	public VipModel VipModel { get; }

	public CharacterDeathModel DeathModel { get; }

	public ArrestingCopModel ArrestingCopModel { get; }

	public IPrimitiveModel<long> MovePlotCooldownEndTs { get; }

	public VehicleMapTransformModel VehicleMapTransformModel { get; }

	public IPrimitiveModel<bool> IsChangingSpot { get; }

	public IPrimitiveModel<long> GetLocationClanConquestObjectsCooldownEndTs { get; }

	public EmotionSlotsModel EmotionSlotsModel { get; }

	public IOwnedItemsModel<EmotionDescription> OwnedEmotionsModel { get; }

	public WeaponSkinsModel WeaponSkinsModel { get; }

	public IOwnedItemsModel<WeaponSkinDescription> OwnedWeaponSkinsModel { get; }

	public IOwnedItemsModel<CharacterBodyDescription> OwnedCharacterBodiesSkins { get; }

	public IOwnedItemsModel<CharacterFBodyDescription> OwnedCharacterFBodiesSkins { get; }

	public IOwnedItemsModel<CharacterBagDescription> OwnedCharacterBagsSkins { get; }

	public IOwnedItemsModel<CharacterMaskDescription> OwnedCharacterMasksSkins { get; }

	public IOwnedItemsModel<CharacterKeychainDescription> OwnedCharacterKeychainsSkins { get; }

	public IOwnedItemsModel<ShopPackDescription> OwnedShopPacks { get; }

	public ShopPackOwnershipModel ShopPackOwnership { get; }

	public BattlePassModel BattlePassModel { get; }

	public BattlePassAwardsModel BattlePassAwards { get; }

	public IPrimitiveModel<bool> IsVehicleLootDroppedOnPlayerLeave { get; }

	public ExpiringResourceModel ChangePlotVehicleExpiringResource { get; }

	public PartyVehicleExitModel PartyVehicleExitModel { get; }

	public BattleCharacterLocationVehicleModel LocationVehicleModel { get; }

	public ExpiringResourceModel SendMessageInChatExpiringResource { get; }

	public IPrimitiveModel<long> RespawnCooldownEndTs { get; }

	public RoleDeathStreaksModel RoleDeathStreaksModel { get; }

	public TattoosModel TattoosModel { get; }

	public CrimesModel CrimesModel { get; }

	public ImprisonmentYearsModel ImprisonmentYears { get; }

	public ImprisonmentYearsModel ClaimedImprisonmentYears { get; }

	public IPrimitiveModel<PrisonEnterTypeDescription> PrisonEnterType { get; }

	public RealmAssetsValuesModel RealmAssetsValues { get; }

	public IPrimitiveModel<bool> IsRealmSessionConvertedToYears { get; }

	public IPrimitiveModel<int> BeforePrisonRealmImprisonmentYears { get; }

	public ExpiringResourceModel ImprisonmentYearsDailyLimit { get; }

	public IPrimitiveModel<bool> IsDebtPaid { get; }

	public IPrimitiveModel<bool> IsDebtImprisonmentYearsBonusUsed { get; }

	public BattlePassPointsModel BattlePassPoints { get; }

	public IPrimitiveModel<TutorialStepDescription> TutorialStep { get; }

	public IPrimitiveModel<long> TutorialLastStepTs { get; }

	public BattleCharacterPoliceCarBreachStateModel PoliceCarBreachState { get; }

	public IPrimitiveModel<int> UpgradesHolderCarEntityId { get; }

	public IPrimitiveModel<CarUpgradesHolderTypeDescription> CarUpgradesHolderType { get; }

	public int BeforePrisonRealmId => 0;

	public IPrimitiveModel<bool> IsPlayerKickedFromClanBattle { get; }

	public IPrimitiveModel<long> PersonalDisconnectTs { get; }

	public IPrimitiveModel<SectorDescription> SelfSector { get; }

	public PlayerFirstAidCabinetModel FirstAidCabinets { get; }

	public CoinsModel CopSalary { get; }

	public BattleCharacterHoldingCellModel HoldingCell { get; }

	public RobberAuthorityModel RobberAuthorityModel { get; }

	public CharacterSpawnedVehicleModel SpawnedVehicleModel { get; }

	public IPrimitiveModel<UserTargetBattleDescription> TargetBattleModel { get; }

	public IPrimitiveModel<bool> IsCopRewardBoxEmpty { get; }

	public IPrimitiveModel<int> CopRewardBoxEntityId { get; }

	public IPrimitiveModel<CopPresetDescription> CopPreset { get; }

	public IPrimitiveModel<bool> CopPresetIsFree { get; }

	public InventoryBackupModel InventoryBackupModel { get; }

	public BackupInventoryPoliceBadgesModel BackupInventoryPoliceBadgesModel { get; }

	public IPrimitiveModel<int> WantedPoints { get; }

	public IPrimitiveModel<long> CopCryBuffEndTs { get; }

	public IPrimitiveModel<long> CopSirenBuffEndTs { get; }

	public IPrimitiveModel<int> CopSirenBuffTargetCarId { get; }

	public IPrimitiveModel<long> CopReinforcementBuffEndTs { get; }

	public BattleEOSModel EOSModel { get; }

	public UnlockedVendorTreeNodesModel UnlockedVendorTreeNodes { get; }

	public ExpiringResourceModel GetLockedVendorTreeNodesPriceItemsCountExpiringResource { get; }

	public ExpiringResourceModel GetCashItemsCountExpiringResource { get; }

	public CharacterLaunderingModel CharacterLaundering { get; }

	public CharacterRouletteRewardModel CharacterRouletteReward { get; }

	public IPrimitiveModel<int> PersonalRepositoryEntityId { get; }

	public IPrimitiveModel<int> PoliceBadgeRepositoryEntityId { get; }

	public PoliceBadgeRepositoryAmountsModel PoliceBadgeRepositoryAmountsModel { get; }

	public AnalyticsTakenCashModel TakenCashModel { get; }

	public IEventsSet<FoundCopData> AssistingCops { get; }

	public ExpiringResourceModel SellCryptoExpiringResource { get; }

	public ExpiringResourceModel BuyCryptoExpiringResource { get; }

	public MailboxModel MailboxModel { get; }

	public BattleReadyCheckModel CopRecruitingReadyCheckModel { get; }

	public AchievementsModel AchievementsModel { get; }

	public AchievementAwardsModel AchievementAwardsModel { get; }

	public UsedTransactionsModel UsedTransactionsModel { get; }

	public LastRoleChangeDataModel LastRoleChangeDataModel { get; }

	public PlayerBattleModel(BattleCharacterConfig config, PlayerBattleData data)
	{
	}
}
