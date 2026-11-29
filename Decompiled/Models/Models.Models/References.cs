using Framework.Replication.Enum;
using Models.References;
using Models.References.Achievement;
using Models.References.Afk;
using Models.References.Aim;
using Models.References.Arrest;
using Models.References.Ban;
using Models.References.Barter;
using Models.References.Battle;
using Models.References.BattlePartyMode;
using Models.References.BattlePass;
using Models.References.Bollard;
using Models.References.BreakableCollider;
using Models.References.Bribe;
using Models.References.Builder;
using Models.References.BuilderLoot;
using Models.References.Building;
using Models.References.BuildingLoot;
using Models.References.Camera;
using Models.References.Car;
using Models.References.Car.Collision;
using Models.References.Car.Settings;
using Models.References.Car.Transmission;
using Models.References.Car.Upgrades;
using Models.References.Cargo;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoExchangeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.CargoSeller;
using Models.References.CargoWorkbench;
using Models.References.Cash.Models.References;
using Models.References.Character;
using Models.References.Character.Customizer;
using Models.References.Character.FallDamage;
using Models.References.CharacterLaundering;
using Models.References.Chat;
using Models.References.City;
using Models.References.Clan;
using Models.References.ClanBattle;
using Models.References.Coins;
using Models.References.Collection;
using Models.References.Container;
using Models.References.Content;
using Models.References.Cop;
using Models.References.CryptoFarm;
using Models.References.CumulativeObjects;
using Models.References.DamageZone;
using Models.References.Debt;
using Models.References.DefenseBlock;
using Models.References.DetentionPoints;
using Models.References.DirtyingSettings;
using Models.References.Door;
using Models.References.Emotion;
using Models.References.FirstAidCabinet;
using Models.References.GrandHeist;
using Models.References.Grenade;
using Models.References.Helicopter;
using Models.References.Helicopter.Settings;
using Models.References.HideObject;
using Models.References.HoldingCell;
using Models.References.Inventory;
using Models.References.Location;
using Models.References.Location.LocationTraders;
using Models.References.Location.LocationVehiclesSpawnPoints;
using Models.References.Loot;
using Models.References.LootNode;
using Models.References.LootObject;
using Models.References.LootObject.Generated;
using Models.References.Mail;
using Models.References.MainMenuExit;
using Models.References.Map;
using Models.References.Melee;
using Models.References.MetalDetector;
using Models.References.MoneyWorkbench;
using Models.References.Nickname;
using Models.References.Party;
using Models.References.PersonalDisconnectTimer;
using Models.References.PersonalRepository;
using Models.References.Physics;
using Models.References.Plot;
using Models.References.PlotContainers;
using Models.References.PlotLoot;
using Models.References.PointOfInterest;
using Models.References.PoliceBadgeRepository;
using Models.References.PoopPile;
using Models.References.Prison;
using Models.References.RandomStaticGeometry;
using Models.References.Realm;
using Models.References.Robber;
using Models.References.RobberAuthority;
using Models.References.Roulette;
using Models.References.Safe;
using Models.References.SecurityAlarm;
using Models.References.SecurityPanel;
using Models.References.Settlement;
using Models.References.SettlementBuilding;
using Models.References.Shelving;
using Models.References.ShopPack;
using Models.References.Steam;
using Models.References.StopRoomByPlayersCount;
using Models.References.Storage;
using Models.References.Surrender;
using Models.References.Tattoo;
using Models.References.TimeEffect;
using Models.References.Trader;
using Models.References.Transaction;
using Models.References.Vehicle;
using Models.References.Vehicle.Seat;
using Models.References.Vehicle.Settings;
using Models.References.Vehicle.Trunk;
using Models.References.Vehicle.Water;
using Models.References.VendorTree;
using Models.References.VigilantNpc;
using Models.References.Vip;
using Models.References.WantedPoints;
using Models.References.Water.Plot;
using Models.References.Weapon;
using Models.References.WindowBlinds;
using References.Attributes;

namespace Models.Models;

[BinarySerializable]
public class References
{
	public ReadOnlyEnum<AchievementDescription> AchievementDescriptions { get; }

	public AfkConfig AfkConfig { get; }

	public AimConfig AimConfig { get; }

	public AlarmCameraConfig AlarmCameraConfig { get; }

	public ReadOnlyEnum<AlarmCarUpgradeDescription> AlarmCarUpgradeDescriptions { get; }

	public ReadOnlyEnum<AmmoDescription> AmmoDescriptions { get; }

	public BattleCharacterAnimatorConfig AnimatorConfig { get; }

	public ArmorConfig ArmorConfig { get; }

	public ReadOnlyEnum<ArmorDescription> ArmorDescriptions { get; }

	public ArrestConfig ArrestConfig { get; }

	public ReadOnlyEnum<BanReasonDescription> BanReasons { get; }

	public ReadOnlyEnum<BarterRecipeDescription> BarterRecipes { get; }

	public ReadOnlyEnum<BarterTraderDescription> BarterTraders { get; }

	public BattleCharacterConfig BattleCharacterConfig { get; }

	public BattleCharacterStaminaConfig BattleCharacterStaminaConfig { get; }

	public BattleDistancesConfig BattleDistancesConfig { get; }

	public BattleModeConfig BattleModeConfig { get; }

	public ReadOnlyEnum<BattleModeDescription> BattleModes { get; }

	public ReadOnlyEnum<BattlePartyFilterDescription> BattlePartyFilters { get; }

	public ReadOnlyEnum<BattlePartyModeDescription> BattlePartyModes { get; }

	public BattlePassConfig BattlePassConfig { get; }

	public ReadOnlyEnum<BattleSettingsDescription> BattleSettings { get; }

	public BattleSettingsConfig BattleSettingsConfig { get; }

	public BattleWorldConfig BattleWorldConfig { get; }

	public BecomeRobberConfig BecomeRobberConfig { get; }

	public ReadOnlyEnum<BillOfSaleDescription> BillOfSaleDescriptions { get; }

	public BollardConfig BollardConfig { get; }

	public ReadOnlyEnum<BoltCutterDescription> BoltCutterDescriptions { get; }

	public BreachConfig BreachConfig { get; }

	public ReadOnlyEnum<BreakableColliderDescription> BreakableColliders { get; }

	public ReadOnlyEnum<BreakableCollidersResetConfig> BreakableCollidersResetConfigs { get; }

	public BribeConfig BribeConfig { get; }

	public BuilderKinematicObjectsControllerConfig BuilderKinematicObjectsControllerConfig { get; }

	public ReadOnlyEnum<BuilderLootDescription> BuilderLoots { get; }

	public BuildingConfig BuildingConfig { get; }

	public BuildingLootConfig BuildingLootConfig { get; }

	public ReadOnlyEnum<BuildingTypeDescription> BuildingTypes { get; }

	public ReadOnlyEnum<CarBonnetToTrunkCollisionDescription> CarBonnetToTrunkCollisionDescriptions { get; }

	public ReadOnlyEnum<CarBurnoutDescription> CarBurnoutDescriptions { get; }

	public CarConfig CarConfig { get; }

	public ReadOnlyEnum<CarDescription> CarDescriptions { get; }

	public ReadOnlyEnum<CargoChargeWorkbenchDescription> CargoChargeWorkbenches { get; }

	public ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeDescription> CargoChargeWorkbenchSpeedupUpgrades { get; }

	public ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> CargoChargeWorkbenchSpeedupUpgradeSlots { get; }

	public ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> CargoChargeWorkbenchSpeedupUpgradeSlotTypes { get; }

	public ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypes { get; }

	public CargoConfig CargoConfig { get; }

	public CargoExchangerConfig CargoExchangerConfig { get; }

	public ReadOnlyEnum<CargoExchangerDescription> CargoExchangers { get; }

	public ReadOnlyEnum<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> CargoExchangeWorkbenchAdditionalSlotUpgrades { get; }

	public ReadOnlyEnum<CargoExchangeWorkbenchDescription> CargoExchangeWorkbenches { get; }

	public ReadOnlyEnum<CargoExchangeWorkbenchSpeedupUpgradeDescription> CargoExchangeWorkbenchSpeedupUpgrades { get; }

	public ReadOnlyEnum<CargoExchangeWorkbenchUpgradeDescription> CargoExchangeWorkbenchUpgrades { get; }

	public CargoInventoryConfig CargoInventoryConfig { get; }

	public ReadOnlyEnum<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptions { get; }

	public ReadOnlyEnum<CargoProductionWorkbenchRecipeDescription> CargoProductionWorkbenchRecipeDescriptions { get; }

	public ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeDescription> CargoProductionWorkbenchResultWeightsUpgradeDescriptions { get; }

	public ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> CargoProductionWorkbenchResultWeightsUpgradeSlotDescriptions { get; }

	public ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescriptions { get; }

	public ReadOnlyEnum<CargoDescription> Cargos { get; }

	public ReadOnlyEnum<CargoSellerDescription> CargoSellers { get; }

	public ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> CargoOpenWorkbenchAdditionalSlotUpgradeDescriptions { get; }

	public ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription> CargoOpenWorkbenchAdditionalSlotUpgradeSlotsDescriptions { get; }

	public CargoOpenWorkbenchConfig CargoOpenWorkbenchConfig { get; }

	public ReadOnlyEnum<CargoOpenWorkbenchDescription> CargoOpenWorkbenchDescriptions { get; }

	public ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeDescription> CargoOpenWorkbenchSpeedupUpgradeDescriptions { get; }

	public ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> CargoOpenWorkbenchSpeedupUpgradeSlots { get; }

	public ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> CargoOpenWorkbenchSpeedupUpgradeSlotTypes { get; }

	public ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoOpenWorkbenchTypeDescriptions { get; }

	public ReadOnlyEnum<CargoOpenWorkbenchUpgradeDescription> CargoOpenWorkbenchUpgradeDescriptions { get; }

	public CargoWorkbenchTypeConfig CargoWorkbenchTypeConfig { get; }

	public ReadOnlyEnum<CarHandlingDescription> CarHandlingDescriptions { get; }

	public ReadOnlyEnum<CarInteractionPointsDescription> CarInteractionPointsDescriptions { get; }

	public ReadOnlyEnum<CarPhysicsDescription> CarPhysicsDescriptions { get; }

	public ReadOnlyEnum<CarPhysicsDragDescription> CarPhysicsDragDescriptions { get; }

	public CarRentConfig CarRentConfig { get; }

	public ReadOnlyEnum<CarSlotDescription> CarSlotDescriptions { get; }

	public ReadOnlyEnum<CarSteeringDescription> CarSteeringDescriptions { get; }

	public CarStuckSurfaceConfig CarStuckSurfaceConfig { get; }

	public ReadOnlyEnum<CarTireFrictionDescription> CarTireFrictionDescriptions { get; }

	public CarTransmissionConfig CarTransmissionConfig { get; }

	public ReadOnlyEnum<CarTransmissionDescription> CarTransmissionDescriptions { get; }

	public ReadOnlyEnum<CarTrunkDescription> CarTrunkDescriptions { get; }

	public CarUpgradeConfig CarUpgradeConfig { get; }

	public ReadOnlyEnum<CarUpgradesDescription> CarUpgradeDescriptions { get; }

	public CarVsCarBonnetToTrunkCollisionConfig CarVsCarBonnetToTrunkCollisionConfig { get; }

	public CarVsCharacterCollisionKnockdownConfig CarVsCharacterCollisionKnockdownConfig { get; }

	public ReadOnlyEnum<CarWheelsBaseDescription> CarWheelsBaseDescriptions { get; }

	public CashConfig CashConfig { get; }

	public PoopPileConfig PoopPileConfig { get; }

	public ReadOnlyEnum<CharacterBagDescription> CharacterBags { get; }

	public ReadOnlyEnum<CharacterBeardDescription> CharacterBeards { get; }

	public ReadOnlyEnum<CharacterBodyDescription> CharacterBodies { get; }

	public ReadOnlyEnum<CharacterEyeColorDescription> CharacterEyeColors { get; }

	public ReadOnlyEnum<CharacterFBodyDescription> CharacterFBodies { get; }

	public ReadOnlyEnum<CharacterFHairDescription> CharacterFHairs { get; }

	public ReadOnlyEnum<CharacterFHeadDescription> CharacterFHeads { get; }

	public ReadOnlyEnum<CharacterFMakeupEyeColorDescription> CharacterFMakeupEyeColors { get; }

	public ReadOnlyEnum<CharacterFMakeupLipColorDescription> CharacterFMakeupLipColors { get; }

	public ReadOnlyEnum<CharacterFMakeupDescription> CharacterFMakeups { get; }

	public ReadOnlyEnum<CharacterFMarkDescription> CharacterFMarks { get; }

	public ReadOnlyEnum<CharacterHairColorDescription> CharacterHairColors { get; }

	public ReadOnlyEnum<CharacterHairDescription> CharacterHairs { get; }

	public ReadOnlyEnum<CharacterHeadDescription> CharacterHeads { get; }

	public CharacterImmuneStateConfig CharacterImmuneStateConfig { get; }

	public CharacterInterruptionConfig CharacterInterruptionConfig { get; }

	public ReadOnlyEnum<CharacterKeychainDescription> CharacterKeychains { get; }

	public ReadOnlyEnum<CharacterMarkDescription> CharacterMarks { get; }

	public ReadOnlyEnum<CharacterMaskDescription> CharacterMasks { get; }

	public ReadOnlyEnum<CharacterSkinColorDescription> CharacterSkinColors { get; }

	public ReadOnlyEnum<ChargedCargoCollectRewardDescription> ChargedCargoCollectRewards { get; }

	public ChatConfig ChatConfig { get; }

	public CityConfig CityConfig { get; }

	public ClanAnnouncementConfig ClanAnnouncementConfig { get; }

	public ClanBattleAuctionConfig ClanBattleAuctionConfig { get; }

	public ReadOnlyEnum<ClanBattleCompetitorsTeamsSizeDescription> ClanBattleCompetitorsTeamsSizes { get; }

	public ClanBattleConfig ClanBattleConfig { get; }

	public ReadOnlyEnum<ClanBattleTierDescription> ClanBattleTiers { get; }

	public ClanConfig ClanConfig { get; }

	public ReadOnlyEnum<ClanConquestObjectTypeDescription> ClanConquestObjectTypes { get; }

	public ReadOnlyEnum<ClanEmblemDescription> ClanEmblemDescriptions { get; }

	public ReadOnlyEnum<ClanInviteSlotDescription> ClanInviteSlotDescriptions { get; }

	public ReadOnlyEnum<ClanLanguageDescription> ClanLanguageDescriptions { get; }

	public ReadOnlyEnum<ClanLogSlotDescription> ClanLogSlotDescriptions { get; }

	public ReadOnlyEnum<ClanMemberSlotDescription> ClanMemberSlotDescriptions { get; }

	public ReadOnlyEnum<ClanRankDescription> ClanRankDescriptions { get; }

	public ClanLogsConfig ClanLogsConfig { get; }

	public ClanNameConfig ClanNameConfig { get; }

	public ReadOnlyEnum<UserClanRequestSlotDescription> UserClanRequestSlotDescriptions { get; }

	public ClanSearchConfig ClanSearchConfig { get; }

	public ClanTagConfig ClanTagConfig { get; }

	public ClanTransactionCoinsConfig ClanTransactionCoinsConfig { get; }

	public CloseSafeDoorConfig CloseSafeDoorConfig { get; }

	public CoinsAccessConfig CoinsAccessConfig { get; }

	public CollectionConfig CollectionConfig { get; }

	public ReadOnlyEnum<CollectionDescription> CollectionDescriptions { get; }

	public ReadOnlyEnum<CollectionTableDescription> CollectionTables { get; }

	public ReadOnlyEnum<CollectionTableSlotDescription> CollectionTableSlotDescriptions { get; }

	public ReadOnlyEnum<CollectionTableUpgradeSlotDescription> CollectionTableUpgradeSlotDescriptions { get; }

	public ReadOnlyEnum<CompoundWallDescription> CompoundWallDescriptions { get; }

	public ReadOnlyEnum<ContainerDrillDescription> ContainerDrillDescriptions { get; }

	public ReadOnlyEnum<ContainerDescription> Containers { get; }

	public ReadOnlyEnum<ContainerTypeDescription> ContainerTypes { get; }

	public ContentConfig ContentConfig { get; }

	public CopConfig CopConfig { get; }

	public ReadOnlyEnum<CopCustomizeDescription> CopCustomizeDescriptions { get; }

	public ReadOnlyEnum<CopPresetDescription> CopPresets { get; }

	public ReadOnlyEnum<CryptoCoinsPackDescription> CryptoCoinsPacks { get; }

	public CryptoWorkbenchConfig CryptoWorkbenchConfig { get; }

	public ReadOnlyEnum<CryptoWorkbenchEfficiencyUpgradeDescription> CryptoWorkbenchEfficiencyUpgradeDescriptions { get; }

	public ReadOnlyEnum<CryptoWorkbenchDescription> CryptoWorkbenchDescriptions { get; }

	public ReadOnlyEnum<CryptoWorkbenchSpeedupUpgradeDescription> CryptoWorkbenchSpeedupUpgradeDescriptions { get; }

	public ReadOnlyEnum<CumulativeCargoDescription> CumulativeCargos { get; }

	public CumulativeChargerConfig CumulativeChargerConfig { get; }

	public ReadOnlyEnum<CumulativeChargerDescription> CumulativeChargers { get; }

	public ReadOnlyEnum<CumulativeItemDescription> CumulativeItems { get; }

	public ReadOnlyEnum<CumulativeItemTypeDescription> CumulativeItemTypes { get; }

	public CurrencyExchangeConfig CurrencyExchangeConfig { get; }

	public CustomizationConfig CustomizationConfig { get; }

	public ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffects { get; }

	public DebtConfig DebtConfig { get; }

	public ReadOnlyEnum<DefenseBlockDefenseModuleDescription> DefenseBlockDefenseModules { get; }

	public ReadOnlyEnum<DefenseBlockDescription> DefenseBlocks { get; }

	public ReadOnlyEnum<DefenseBlockSpecialModuleDescription> DefenseBlockSpecialModules { get; }

	public ReadOnlyEnum<DefenseBlockSpecialModuleTypeDescription> DefenseBlockSpecialModuleTypes { get; }

	public DetentionPointsConfig DetentionPointsConfig { get; }

	public DetentionPointsActionTypeConfig DetentionPointsActionTypeConfig { get; }

	public ReadOnlyEnum<DetentionPointsActionTypeDescription> DetentionPointsActionTypes { get; }

	public ReadOnlyEnum<DoorDescription> Doors { get; }

	public ReadOnlyEnum<DirtyingLevelSettings> DirtyingLevelSettings { get; }

	public DrillConfig DrillConfig { get; }

	public ReadOnlyEnum<EcuCarUpgradeDescription> EcuCarUpgrades { get; }

	public ReadOnlyEnum<EmotionBlendTreeDescription> EmotionBlendTrees { get; }

	public ReadOnlyEnum<EmotionDescription> Emotions { get; }

	public ReadOnlyEnum<EngineCoolingCarUpgradeDescription> EngineCoolingCarUpgradeDescriptions { get; }

	public EvictConfig EvictConfig { get; }

	public CharacterLaunderingConfig CharacterLaunderingConfig { get; }

	public FallDamageConfig FallDamageConfig { get; }

	public ReadOnlyEnum<FirstAidCabinetDescription> FirstAidCabinetDescriptions { get; }

	public ReadOnlyEnum<FirstAidCabinetSlotDescription> FirstAidCabinetSlots { get; }

	public FirstAidCabinetConfig FirstAidCabinetConfig { get; }

	public ReadOnlyEnum<GrandHeistDescription> GrandHeists { get; }

	public ReadOnlyEnum<GrenadeDescription> GrenadeDescriptions { get; }

	public ReadOnlyEnum<HealItemDescription> HealItemDescriptions { get; }

	public ReadOnlyEnum<HelicopterChassisDescription> HelicopterChassisDescriptions { get; }

	public HelicopterConfig HelicopterConfig { get; }

	public ReadOnlyEnum<HelicopterDescription> HelicopterDescriptions { get; }

	public ReadOnlyEnum<HelicopterHandlingDescription> HelicopterHandlingDescriptions { get; }

	public ReadOnlyEnum<HelicopterInteractionPointsDescription> HelicopterInteractionPointsDescriptions { get; }

	public ReadOnlyEnum<HelicopterPhysicsDescription> HelicopterPhysicsDescriptions { get; }

	public HelicopterReplicationConfig HelicopterReplicationConfig { get; }

	public ReadOnlyEnum<HelicopterRotorsDescription> HelicopterRotorsDescriptions { get; }

	public ReadOnlyEnum<HelicopterSlotDescription> HelicopterSlotDescriptions { get; }

	public ReadOnlyEnum<HelicopterTrunkDescription> HelicopterTrunkDescriptions { get; }

	public ReadOnlyEnum<HelicopterWheelsBaseDescription> HelicopterWheelsBaseDescriptions { get; }

	public ReadOnlyEnum<HideObjectDescription> HideObjects { get; }

	public HoldingCellConfig HoldingCellConfig { get; }

	public ReadOnlyEnum<HornCarUpgradeDescription> HornCarUpgradeDescriptions { get; }

	public ImprisonmentYearsConfig ImprisonmentYearsConfig { get; }

	public ReadOnlyEnum<InventoryCellsSizeDescription> InventoryCellsSizes { get; }

	public InventoryItemCellsSize InventoryItemCellsSize { get; }

	public ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptions { get; }

	public ReadOnlyEnum<InventoryItemSellPriceModifier> InventoryItemSellPriceModifiers { get; }

	public ReadOnlyEnum<InventoryItemsPriceDescription> InventoryItemsPrices { get; }

	public InventorySizeConfig InventorySizeConfig { get; }

	public KnockdownStateConfig KnockdownStateConfig { get; }

	public ReadOnlyEnum<LocationCharacterSlotsDescription> LocationCharacterSlots { get; }

	public ReadOnlyEnum<LocationReplicationGridDescription> LocationReplicationGrids { get; }

	public LootConfig LootConfig { get; }

	public LootNodeConfig LootNodeConfig { get; }

	public ReadOnlyEnum<LootNodeDescription> LootNodes { get; }

	public ReadOnlyEnum<LootNodeLootDescription> LootNodeLoots { get; }

	public LootNotificationConfig LootNotificationConfig { get; }

	public ReadOnlyEnum<LootObjectCollidersDescription> LootObjectColliders { get; }

	public ReadOnlyEnum<LootObjectItemDescription> LootObjectItems { get; }

	public LootTriggerConfig LootTriggerConfig { get; }

	public MailConfig MailConfig { get; }

	public ReadOnlyEnum<MailDescription> MailDescriptions { get; }

	public ReadOnlyEnum<MainBuildingDescription> MainBuildingDescriptions { get; }

	public ReadOnlyEnum<MainBuildingDoorSlotDescription> MainBuildingDoorSlots { get; }

	public ReadOnlyEnum<MainBuildingPlotWaterZoneSlotDescription> MainBuildingPlotWaterZoneSlots { get; }

	public ReadOnlyEnum<MainBuildingWindowBlindsSlotDescription> MainBuildingWindowBlindsSlots { get; }

	public MainMenuExitConfig MainMenuExitConfig { get; }

	public MeleeAttackConfig MeleeAttackConfig { get; }

	public ReadOnlyEnum<MetalDetectorDescription> MetalDetectors { get; }

	public MinimapConfig MinimapConfig { get; }

	public MonetizationConfig MonetizationConfig { get; }

	public MoneyWorkbenchBonusConfig MoneyWorkbenchBonusConfig { get; }

	public ReadOnlyEnum<MoneyWorkbenchDescription> MoneyWorkbenchDescriptions { get; }

	public ReadOnlyEnum<MoneyWorkbenchSpeedupUpgradeDescription> MoneyWorkbenchSpeedupUpgradeDescriptions { get; }

	public ReadOnlyEnum<MoneyWorkbenchUpgradeDescription> MoneyWorkbenchUpgradeDescriptions { get; }

	public NicknameConfig NicknameConfig { get; }

	public ReadOnlyEnum<NitroCarUpgradeDescription> NitroCarUpgradeDescriptions { get; }

	public NPCConfig NpcConfig { get; }

	public ReadOnlyEnum<NPCDescription> Npcs { get; }

	public ReadOnlyEnum<OutbuildingDescription> OutbuildingDescriptions { get; }

	public OwnedSettlementConfig OwnedSettlementConfig { get; }

	public PartyConfig PartyConfig { get; }

	public PersonalDisconnectTimerConfig PersonalDisconnectTimerConfig { get; }

	public PersonalRepositoryConfig PersonalRepositoryConfig { get; }

	public ReadOnlyEnum<PhysicsCameraDescription> PhysicsCameras { get; }

	public ReadOnlyEnum<PhysicsCapsuleDescription> PhysicsCapsules { get; }

	public PhysicsMaterialConfig PhysicsMaterialConfig { get; }

	public ReadOnlyEnum<PhysicsMetalDetectorDescription> PhysicsMetalDetectors { get; }

	public ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptions { get; }

	public PlayerRolesConfig PlayerRolesConfig { get; }

	public ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> PlotBuildingCargoWorkbenchSlots { get; }

	public PlotBuildingConfig PlotBuildingConfig { get; }

	public ReadOnlyEnum<PlotBuildingDecoderDescription> PlotBuildingDecoderDescriptions { get; }

	public ReadOnlyEnum<PlotBuildingDefenseSettingsDescription> PlotBuildingDefenseSettingDescriptions { get; }

	public ReadOnlyEnum<PlotCarSlotDescription> PlotCarSlots { get; }

	public ReadOnlyEnum<PlotContainerDescription> PlotContainerDescriptions { get; }

	public ReadOnlyEnum<PlotContainerContextDescription> PlotContainerContextDescriptions { get; }

	public PlotLootConfig PlotLootConfig { get; }

	public PlotSpotConfig PlotSpotConfig { get; }

	public ReadOnlyEnum<PocketSlotDescription> PocketSlotDescriptions { get; }

	public PointOfInterestConfig PointOfInterestConfig { get; }

	public ReadOnlyEnum<PointOfInterestDescription> PointOfInterestDescription { get; }

	public ReadOnlyEnum<PoliceBadgeDescription> PoliceBadges { get; }

	public PoliceBadgeRepositoryConfig PoliceBadgeRepositoryConfig { get; }

	public ReadOnlyEnum<PoliceCarTrunkDescription> PoliceCarTrunkDescriptions { get; }

	public ReadOnlyEnum<PoliceRadioCarUpgradeDescription> PoliceRadioCarUpgradeDescriptions { get; }

	public RandomStaticGeometryConfig RandomStaticGeometryConfig { get; }

	public RealmConfig RealmConfig { get; }

	public RealmNamesConfig RealmNamesConfig { get; }

	public RealmTiersConfig RealmTiersConfig { get; }

	public RealmVersionedDescriptionValues RealmVersions { get; }

	public ReadOnlyEnum<RegionClusterDescription> RegionClusters { get; }

	public ReadOnlyEnum<ReliableNotificationDescription> ReliableNotifications { get; }

	public ReportConfig ReportConfig { get; }

	public ReadOnlyEnum<ReportReasonDescription> ReportReasons { get; }

	public ReadOnlyEnum<RestoreArmorDescription> RestoreArmorDescriptions { get; }

	public ReadOnlyEnum<RobberAuthorityLevelDescription> RobberAuthorityLevels { get; }

	public RobberAuthorityPointsConfig RobberAuthorityPointsConfig { get; }

	public RouletteBetOddsConfig RouletteBetOddsConfig { get; }

	public ReadOnlyEnum<RouletteChipDescription> RouletteChipDescriptions { get; }

	public ReadOnlyEnum<RoulettePhaseDescription> RoulettePhaseDescriptions { get; }

	public ReadOnlyEnum<RouletteBetDescription> RouletteBetDescriptions { get; }

	public RouletteConfig RouletteConfig { get; }

	public ReadOnlyEnum<BattlePassDescription> BattlePassDescriptions { get; }

	public ReadOnlyEnum<BattlePassRandomItemDescription> BattlePassRandomItems { get; }

	public SectorCenterConfig SectorCenterConfig { get; }

	public ReadOnlyEnum<SectorDescription> SectorDescriptions { get; }

	public SecurityAlarmConfig SecurityAlarmConfig { get; }

	public ReadOnlyEnum<SecurityPanelDescription> SecurityPanels { get; }

	public SerializationConfig SerializationConfig { get; }

	public ReadOnlyEnum<SettlementBuildingDescription> SettlementBuildingDescriptions { get; }

	public SettlementNameConfig SettlementNameConfig { get; }

	public ReadOnlyEnum<ShelvingDescription> ShelvingDescriptions { get; }

	public ReadOnlyEnum<ShelvingSlotDescription> ShelvingSlots { get; }

	public ReadOnlyEnum<ShopPackDescription> ShopPackDescriptions { get; }

	public SkeletonConfig SkeletonConfig { get; }

	public SkeletonHitBoxConfig SkeletonHitBoxConfig { get; }

	public ReadOnlyEnum<SteamCurrencyDescription> SteamCurrencies { get; }

	public ReadOnlyEnum<SteamLanguageDescription> SteamLanguages { get; }

	public ReadOnlyEnum<SteeringRackCarUpgradeDescription> SteeringRackCarUpgradeDescriptions { get; }

	public StopRoomByPlayersCountConfig StopRoomByPlayersCountConfig { get; }

	public ReadOnlyEnum<StorageDescription> StorageDescriptions { get; }

	public ReadOnlyEnum<StorageSlotDescription> StorageSlots { get; }

	public SuicideConfig SuicideConfig { get; }

	public SurrenderCommandConfig SurrenderCommandConfig { get; }

	public SurrenderConfig SurrenderConfig { get; }

	public ReadOnlyEnum<SuspensionCarUpgradeDescription> SuspensionCarUpgradeDescriptions { get; }

	public TattooGradeConfig TattooGradeConfig { get; }

	public ReadOnlyEnum<TattooDescription> Tattoos { get; }

	public ReadOnlyEnum<ThrowableItemDescription> ThrowableItemDescriptions { get; }

	public ReadOnlyEnum<ThrowableItemTypeDescription> ThrowableItemTypeDescriptions { get; }

	public ReadOnlyEnum<TierDescription> TierDescriptions { get; }

	public ReadOnlyEnum<TimeEffectDescription> TimeEffectDescriptions { get; }

	public ReadOnlyEnum<TimeEffectTypeDescription> TimeEffectTypeDescriptions { get; }

	public TraderConfig TraderConfig { get; }

	public TraderInventoryConfig TraderInventoryConfig { get; }

	public ReadOnlyEnum<TraderInventoryDescription> TraderInventoryDescriptions { get; }

	public ReadOnlyEnum<TransactionDescription> Transactions { get; }

	public ReadOnlyEnum<TransactionTierDescription> TransactionTiers { get; }

	public ReadOnlyEnum<TrunkInventoryCarUpgradeDescription> TrunkInventoryCarUpgradeDescriptions { get; }

	public ReadOnlyEnum<TrunkCargoInventoryCarUpgradeDescription> TrunkCargoInventoryCarUpgradeDescriptions { get; }

	public ReadOnlyEnum<TurbochargerCarUpgradeDescription> TurbochargerCarUpgradeDescriptions { get; }

	public UnlockSafeDoorConfig UnlockSafeDoorConfig { get; }

	public ReadOnlyEnum<UsableItemDescription> UsableItemDescriptions { get; }

	public ReadOnlyEnum<UsableItemTypeDescription> UsableItemTypeDescriptions { get; }

	public ReadOnlyEnum<VehicleCollidersDescription> VehicleCollidersDescriptions { get; }

	public VehicleConfig VehicleConfig { get; }

	public ReadOnlyEnum<VehicleDrownPointsDescription> VehicleDrownPointsDescriptions { get; }

	public ReadOnlyEnum<VehicleEngineDescription> VehicleEngineDescriptions { get; }

	public ReadOnlyEnum<VehicleInteractDescription> VehicleInteractDescriptions { get; }

	public ReadOnlyEnum<VehicleSeatsDescription> VehicleSeatsDescriptions { get; }

	public VehicleSpawnConfig VehicleSpawnConfig { get; }

	public ReadOnlyEnum<VehicleSpawnPointDescription> VehicleSpawnPoints { get; }

	public ReadOnlyEnum<VehicleSuspensionDescription> VehicleSuspensionDescriptions { get; }

	public ReadOnlyEnum<VehicleTrunkInventorySettingsDescription> VehicleTrunkInventorySettingsDescriptions { get; }

	public VendorTreeConfig VendorTreeConfig { get; }

	public ReadOnlyEnum<VendorTreeNodeDescription> VendorTreeNodes { get; }

	public ReadOnlyEnum<VideoCardDescription> VideoCardDescriptions { get; }

	public ReadOnlyEnum<VigilantNpcDescription> VigilantNpcs { get; }

	public VipConfig VipConfig { get; }

	public ReadOnlyEnum<VipTariffDescription> VipTariffDescriptions { get; }

	public WantedPointsConfig WantedPointsConfig { get; }

	public ReadOnlyEnum<WeaponAimCameraDescription> WeaponAimCameraDescriptions { get; }

	public ReadOnlyEnum<WeaponAimModeDescription> WeaponAimModeDescriptions { get; }

	public ReadOnlyEnum<WeaponBaseDescription> WeaponBaseDescriptions { get; }

	public ReadOnlyEnum<WeaponCharacterSpeedDescription> WeaponCharacterSpeedDescriptions { get; }

	public ReadOnlyEnum<WeaponDescription> WeaponDescriptions { get; }

	public ReadOnlyEnum<WeaponReloadTypeDescription> WeaponReloadTypeDescriptions { get; }

	public ReadOnlyEnum<WeaponShotPatternDescription> WeaponShotPatternDescriptions { get; }

	public ReadOnlyEnum<WeaponSkinDescription> WeaponSkinDescriptions { get; }

	public ReadOnlyEnum<WeaponSpreadDescription> WeaponSpreadDescriptions { get; }

	public References(ReadOnlyEnum<AchievementDescription> achievementDescriptions, AfkConfig afkConfig, AimConfig aimConfig, AlarmCameraConfig alarmCameraConfig, ReadOnlyEnum<AlarmCarUpgradeDescription> alarmCarUpgradeDescriptions, ReadOnlyEnum<AmmoDescription> ammoDescriptions, BattleCharacterAnimatorConfig animatorConfig, ArmorConfig armorConfig, ReadOnlyEnum<ArmorDescription> armorDescriptions, ArrestConfig arrestConfig, ReadOnlyEnum<BanReasonDescription> banReasons, ReadOnlyEnum<BarterRecipeDescription> barterRecipes, ReadOnlyEnum<BarterTraderDescription> barterTraders, BattleCharacterConfig battleCharacterConfig, BattleCharacterStaminaConfig battleCharacterStaminaConfig, BattleDistancesConfig battleDistancesConfig, BattleModeConfig battleModeConfig, ReadOnlyEnum<BattleModeDescription> battleModes, ReadOnlyEnum<BattlePartyFilterDescription> battlePartyFilters, ReadOnlyEnum<BattlePartyModeDescription> battlePartyModes, BattlePassConfig battlePassConfig, ReadOnlyEnum<BattleSettingsDescription> battleSettings, BattleSettingsConfig battleSettingsConfig, BattleWorldConfig battleWorldConfig, BecomeRobberConfig becomeRobberConfig, ReadOnlyEnum<BillOfSaleDescription> billOfSaleDescriptions, BollardConfig bollardConfig, ReadOnlyEnum<BoltCutterDescription> boltCutterDescriptions, BreachConfig breachConfig, ReadOnlyEnum<BreakableColliderDescription> breakableColliders, ReadOnlyEnum<BreakableCollidersResetConfig> breakableCollidersResetConfigs, BribeConfig bribeConfig, BuilderKinematicObjectsControllerConfig builderKinematicObjectsControllerConfig, ReadOnlyEnum<BuilderLootDescription> builderLoots, BuildingConfig buildingConfig, BuildingLootConfig buildingLootConfig, ReadOnlyEnum<BuildingTypeDescription> buildingTypes, ReadOnlyEnum<CarBonnetToTrunkCollisionDescription> carBonnetToTrunkCollisionDescriptions, ReadOnlyEnum<CarBurnoutDescription> carBurnoutDescriptions, CarConfig carConfig, ReadOnlyEnum<CarDescription> carDescriptions, ReadOnlyEnum<CargoChargeWorkbenchDescription> cargoChargeWorkbenches, ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeDescription> cargoChargeWorkbenchSpeedupUpgrades, ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> cargoChargeWorkbenchSpeedupUpgradeSlots, ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> cargoChargeWorkbenchSpeedupUpgradeSlotTypes, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> cargoChargeWorkbenchTypes, CargoConfig cargoConfig, CargoExchangerConfig cargoExchangerConfig, ReadOnlyEnum<CargoExchangerDescription> cargoExchangers, ReadOnlyEnum<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> cargoExchangeWorkbenchAdditionalSlotUpgrades, ReadOnlyEnum<CargoExchangeWorkbenchDescription> cargoExchangeWorkbenches, ReadOnlyEnum<CargoExchangeWorkbenchSpeedupUpgradeDescription> cargoExchangeWorkbenchSpeedupUpgrades, ReadOnlyEnum<CargoExchangeWorkbenchUpgradeDescription> cargoExchangeWorkbenchUpgrades, CargoInventoryConfig cargoInventoryConfig, ReadOnlyEnum<CargoProductionWorkbenchDescription> cargoProductionWorkbenchDescriptions, ReadOnlyEnum<CargoProductionWorkbenchRecipeDescription> cargoProductionWorkbenchRecipeDescriptions, ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeDescription> cargoProductionWorkbenchResultWeightsUpgradeDescriptions, ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> cargoProductionWorkbenchResultWeightsUpgradeSlotDescriptions, ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> cargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescriptions, ReadOnlyEnum<CargoDescription> cargos, ReadOnlyEnum<CargoSellerDescription> cargoSellers, ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> cargoOpenWorkbenchAdditionalSlotUpgradeDescriptions, ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription> cargoOpenWorkbenchAdditionalSlotUpgradeSlotsDescriptions, CargoOpenWorkbenchConfig cargoOpenWorkbenchConfig, ReadOnlyEnum<CargoOpenWorkbenchDescription> cargoOpenWorkbenchDescriptions, ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeDescription> cargoOpenWorkbenchSpeedupUpgradeDescriptions, ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> cargoOpenWorkbenchSpeedupUpgradeSlots, ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> cargoOpenWorkbenchSpeedupUpgradeSlotTypes, ReadOnlyEnum<CargoWorkbenchTypeDescription> cargoOpenWorkbenchTypeDescriptions, ReadOnlyEnum<CargoOpenWorkbenchUpgradeDescription> cargoOpenWorkbenchUpgradeDescriptions, CargoWorkbenchTypeConfig cargoWorkbenchTypeConfig, ReadOnlyEnum<CarHandlingDescription> carHandlingDescriptions, ReadOnlyEnum<CarInteractionPointsDescription> carInteractionPointsDescriptions, ReadOnlyEnum<CarPhysicsDescription> carPhysicsDescriptions, ReadOnlyEnum<CarPhysicsDragDescription> carPhysicsDragDescriptions, CarRentConfig carRentConfig, ReadOnlyEnum<CarSlotDescription> carSlotDescriptions, ReadOnlyEnum<CarSteeringDescription> carSteeringDescriptions, CarStuckSurfaceConfig carStuckSurfaceConfig, ReadOnlyEnum<CarTireFrictionDescription> carTireFrictionDescriptions, CarTransmissionConfig carTransmissionConfig, ReadOnlyEnum<CarTransmissionDescription> carTransmissionDescriptions, ReadOnlyEnum<CarTrunkDescription> carTrunkDescriptions, CarUpgradeConfig carUpgradeConfig, ReadOnlyEnum<CarUpgradesDescription> carUpgradeDescriptions, CarVsCarBonnetToTrunkCollisionConfig carVsCarBonnetToTrunkCollisionConfig, CarVsCharacterCollisionKnockdownConfig carVsCharacterCollisionKnockdownConfig, ReadOnlyEnum<CarWheelsBaseDescription> carWheelsBaseDescriptions, CashConfig cashConfig, PoopPileConfig poopPileConfig, ReadOnlyEnum<CharacterBagDescription> characterBags, ReadOnlyEnum<CharacterBeardDescription> characterBeards, ReadOnlyEnum<CharacterBodyDescription> characterBodies, ReadOnlyEnum<CharacterEyeColorDescription> characterEyeColors, ReadOnlyEnum<CharacterFBodyDescription> characterFBodies, ReadOnlyEnum<CharacterFHairDescription> characterFHairs, ReadOnlyEnum<CharacterFHeadDescription> characterFHeads, ReadOnlyEnum<CharacterFMakeupEyeColorDescription> characterFMakeupEyeColors, ReadOnlyEnum<CharacterFMakeupLipColorDescription> characterFMakeupLipColors, ReadOnlyEnum<CharacterFMakeupDescription> characterFMakeups, ReadOnlyEnum<CharacterFMarkDescription> characterFMarks, ReadOnlyEnum<CharacterHairColorDescription> characterHairColors, ReadOnlyEnum<CharacterHairDescription> characterHairs, ReadOnlyEnum<CharacterHeadDescription> characterHeads, CharacterImmuneStateConfig characterImmuneStateConfig, CharacterInterruptionConfig characterInterruptionConfig, ReadOnlyEnum<CharacterKeychainDescription> characterKeychains, ReadOnlyEnum<CharacterMarkDescription> characterMarks, ReadOnlyEnum<CharacterMaskDescription> characterMasks, ReadOnlyEnum<CharacterSkinColorDescription> characterSkinColors, ReadOnlyEnum<ChargedCargoCollectRewardDescription> chargedCargoCollectRewards, ChatConfig chatConfig, CityConfig cityConfig, ClanAnnouncementConfig clanAnnouncementConfig, ClanBattleAuctionConfig clanBattleAuctionConfig, ReadOnlyEnum<ClanBattleCompetitorsTeamsSizeDescription> clanBattleCompetitorsTeamsSizes, ClanBattleConfig clanBattleConfig, ReadOnlyEnum<ClanBattleTierDescription> clanBattleTiers, ClanConfig clanConfig, ReadOnlyEnum<ClanConquestObjectTypeDescription> clanConquestObjectTypes, ReadOnlyEnum<ClanEmblemDescription> clanEmblemDescriptions, ReadOnlyEnum<ClanInviteSlotDescription> clanInviteSlotDescriptions, ReadOnlyEnum<ClanLanguageDescription> clanLanguageDescriptions, ReadOnlyEnum<ClanLogSlotDescription> clanLogSlotDescriptions, ReadOnlyEnum<ClanMemberSlotDescription> clanMemberSlotDescriptions, ReadOnlyEnum<ClanRankDescription> clanRankDescriptions, ClanLogsConfig clanLogsConfig, ClanNameConfig clanNameConfig, ReadOnlyEnum<UserClanRequestSlotDescription> userClanRequestSlotDescriptions, ClanSearchConfig clanSearchConfig, ClanTagConfig clanTagConfig, ClanTransactionCoinsConfig clanTransactionCoinsConfig, CloseSafeDoorConfig closeSafeDoorConfig, CoinsAccessConfig coinsAccessConfig, CollectionConfig collectionConfig, ReadOnlyEnum<CollectionDescription> collectionDescriptions, ReadOnlyEnum<CollectionTableDescription> collectionTables, ReadOnlyEnum<CollectionTableSlotDescription> collectionTableSlotDescriptions, ReadOnlyEnum<CollectionTableUpgradeSlotDescription> collectionTableUpgradeSlotDescriptions, ReadOnlyEnum<CompoundWallDescription> compoundWallDescriptions, ReadOnlyEnum<ContainerDrillDescription> containerDrillDescriptions, ReadOnlyEnum<ContainerDescription> containers, ReadOnlyEnum<ContainerTypeDescription> containerTypes, ContentConfig contentConfig, CopConfig copConfig, ReadOnlyEnum<CopCustomizeDescription> copCustomizeDescriptions, ReadOnlyEnum<CopPresetDescription> copPresets, ReadOnlyEnum<CryptoCoinsPackDescription> cryptoCoinsPacks, CryptoWorkbenchConfig cryptoWorkbenchConfig, ReadOnlyEnum<CryptoWorkbenchEfficiencyUpgradeDescription> cryptoWorkbenchEfficiencyUpgradeDescriptions, ReadOnlyEnum<CryptoWorkbenchDescription> cryptoWorkbenchDescriptions, ReadOnlyEnum<CryptoWorkbenchSpeedupUpgradeDescription> cryptoWorkbenchSpeedupUpgradeDescriptions, ReadOnlyEnum<CumulativeCargoDescription> cumulativeCargos, CumulativeChargerConfig cumulativeChargerConfig, ReadOnlyEnum<CumulativeChargerDescription> cumulativeChargers, ReadOnlyEnum<CumulativeItemDescription> cumulativeItems, ReadOnlyEnum<CumulativeItemTypeDescription> cumulativeItemTypes, CurrencyExchangeConfig currencyExchangeConfig, CustomizationConfig customizationConfig, ReadOnlyEnum<DamageZoneEffectDescription> damageZoneEffects, DebtConfig debtConfig, ReadOnlyEnum<DefenseBlockDefenseModuleDescription> defenseBlockDefenseModules, ReadOnlyEnum<DefenseBlockDescription> defenseBlocks, ReadOnlyEnum<DefenseBlockSpecialModuleDescription> defenseBlockSpecialModules, ReadOnlyEnum<DefenseBlockSpecialModuleTypeDescription> defenseBlockSpecialModuleTypes, DetentionPointsConfig detentionPointsConfig, DetentionPointsActionTypeConfig detentionPointsActionTypeConfig, ReadOnlyEnum<DetentionPointsActionTypeDescription> detentionPointsActionTypes, ReadOnlyEnum<DoorDescription> doors, ReadOnlyEnum<DirtyingLevelSettings> dirtyingLevelSettings, DrillConfig drillConfig, ReadOnlyEnum<EcuCarUpgradeDescription> ecuCarUpgrades, ReadOnlyEnum<EmotionBlendTreeDescription> emotionBlendTrees, ReadOnlyEnum<EmotionDescription> emotions, ReadOnlyEnum<EngineCoolingCarUpgradeDescription> engineCoolingCarUpgradeDescriptions, EvictConfig evictConfig, CharacterLaunderingConfig characterLaunderingConfig, FallDamageConfig fallDamageConfig, ReadOnlyEnum<FirstAidCabinetDescription> firstAidCabinetDescriptions, ReadOnlyEnum<FirstAidCabinetSlotDescription> firstAidCabinetSlots, FirstAidCabinetConfig firstAidCabinetConfig, ReadOnlyEnum<GrandHeistDescription> grandHeists, ReadOnlyEnum<GrenadeDescription> grenadeDescriptions, ReadOnlyEnum<HealItemDescription> healItemDescriptions, ReadOnlyEnum<HelicopterChassisDescription> helicopterChassisDescriptions, HelicopterConfig helicopterConfig, ReadOnlyEnum<HelicopterDescription> helicopterDescriptions, ReadOnlyEnum<HelicopterHandlingDescription> helicopterHandlingDescriptions, ReadOnlyEnum<HelicopterInteractionPointsDescription> helicopterInteractionPointsDescriptions, ReadOnlyEnum<HelicopterPhysicsDescription> helicopterPhysicsDescriptions, HelicopterReplicationConfig helicopterReplicationConfig, ReadOnlyEnum<HelicopterRotorsDescription> helicopterRotorsDescriptions, ReadOnlyEnum<HelicopterSlotDescription> helicopterSlotDescriptions, ReadOnlyEnum<HelicopterTrunkDescription> helicopterTrunkDescriptions, ReadOnlyEnum<HelicopterWheelsBaseDescription> helicopterWheelsBaseDescriptions, ReadOnlyEnum<HideObjectDescription> hideObjects, HoldingCellConfig holdingCellConfig, ReadOnlyEnum<HornCarUpgradeDescription> hornCarUpgradeDescriptions, ImprisonmentYearsConfig imprisonmentYearsConfig, ReadOnlyEnum<InventoryCellsSizeDescription> inventoryCellsSizes, InventoryItemCellsSize inventoryItemCellsSize, ReadOnlyEnum<InventoryItemDescription> inventoryItemDescriptions, ReadOnlyEnum<InventoryItemSellPriceModifier> inventoryItemSellPriceModifiers, ReadOnlyEnum<InventoryItemsPriceDescription> inventoryItemsPrices, InventorySizeConfig inventorySizeConfig, KnockdownStateConfig knockdownStateConfig, ReadOnlyEnum<LocationCharacterSlotsDescription> locationCharacterSlots, ReadOnlyEnum<LocationReplicationGridDescription> locationReplicationGrids, LootConfig lootConfig, LootNodeConfig lootNodeConfig, ReadOnlyEnum<LootNodeDescription> lootNodes, ReadOnlyEnum<LootNodeLootDescription> lootNodeLoots, LootNotificationConfig lootNotificationConfig, ReadOnlyEnum<LootObjectCollidersDescription> lootObjectColliders, ReadOnlyEnum<LootObjectItemDescription> lootObjectItems, LootTriggerConfig lootTriggerConfig, MailConfig mailConfig, ReadOnlyEnum<MailDescription> mailDescriptions, ReadOnlyEnum<MainBuildingDescription> mainBuildingDescriptions, ReadOnlyEnum<MainBuildingDoorSlotDescription> mainBuildingDoorSlots, ReadOnlyEnum<MainBuildingPlotWaterZoneSlotDescription> mainBuildingPlotWaterZoneSlots, ReadOnlyEnum<MainBuildingWindowBlindsSlotDescription> mainBuildingWindowBlindsSlots, MainMenuExitConfig mainMenuExitConfig, MeleeAttackConfig meleeAttackConfig, ReadOnlyEnum<MetalDetectorDescription> metalDetectors, MinimapConfig minimapConfig, MonetizationConfig monetizationConfig, MoneyWorkbenchBonusConfig moneyWorkbenchBonusConfig, ReadOnlyEnum<MoneyWorkbenchDescription> moneyWorkbenchDescriptions, ReadOnlyEnum<MoneyWorkbenchSpeedupUpgradeDescription> moneyWorkbenchSpeedupUpgradeDescriptions, ReadOnlyEnum<MoneyWorkbenchUpgradeDescription> moneyWorkbenchUpgradeDescriptions, NicknameConfig nicknameConfig, ReadOnlyEnum<NitroCarUpgradeDescription> nitroCarUpgradeDescriptions, NPCConfig npcConfig, ReadOnlyEnum<NPCDescription> npcs, ReadOnlyEnum<OutbuildingDescription> outbuildingDescriptions, OwnedSettlementConfig ownedSettlementConfig, PartyConfig partyConfig, PersonalDisconnectTimerConfig personalDisconnectTimerConfig, PersonalRepositoryConfig personalRepositoryConfig, ReadOnlyEnum<PhysicsCameraDescription> physicsCameras, ReadOnlyEnum<PhysicsCapsuleDescription> physicsCapsules, PhysicsMaterialConfig physicsMaterialConfig, ReadOnlyEnum<PhysicsMetalDetectorDescription> physicsMetalDetectors, ReadOnlyEnum<PlayerRoleDescription> playerRoleDescriptions, PlayerRolesConfig playerRolesConfig, ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> plotBuildingCargoWorkbenchSlots, PlotBuildingConfig plotBuildingConfig, ReadOnlyEnum<PlotBuildingDecoderDescription> plotBuildingDecoderDescriptions, ReadOnlyEnum<PlotBuildingDefenseSettingsDescription> plotBuildingDefenseSettingDescriptions, ReadOnlyEnum<PlotCarSlotDescription> plotCarSlots, ReadOnlyEnum<PlotContainerDescription> plotContainerDescriptions, ReadOnlyEnum<PlotContainerContextDescription> plotContainerContextDescriptions, PlotLootConfig plotLootConfig, PlotSpotConfig plotSpotConfig, ReadOnlyEnum<PocketSlotDescription> pocketSlotDescriptions, ReadOnlyEnum<PointOfInterestDescription> pointOfInterestDescription, ReadOnlyEnum<PoliceBadgeDescription> policeBadges, PoliceBadgeRepositoryConfig policeBadgeRepositoryConfig, ReadOnlyEnum<PoliceCarTrunkDescription> policeCarTrunkDescriptions, ReadOnlyEnum<PoliceRadioCarUpgradeDescription> policeRadioCarUpgradeDescriptions, RandomStaticGeometryConfig randomStaticGeometryConfig, RealmConfig realmConfig, RealmNamesConfig realmNamesConfig, RealmTiersConfig realmTiersConfig, RealmVersionedDescriptionValues realmVersions, ReadOnlyEnum<RegionClusterDescription> regionClusters, ReadOnlyEnum<ReliableNotificationDescription> reliableNotifications, ReportConfig reportConfig, ReadOnlyEnum<ReportReasonDescription> reportReasons, ReadOnlyEnum<RestoreArmorDescription> restoreArmorDescriptions, ReadOnlyEnum<RobberAuthorityLevelDescription> robberAuthorityLevels, RobberAuthorityPointsConfig robberAuthorityPointsConfig, RouletteBetOddsConfig rouletteBetOddsConfig, ReadOnlyEnum<RouletteChipDescription> rouletteChipDescriptions, ReadOnlyEnum<RoulettePhaseDescription> roulettePhaseDescriptions, ReadOnlyEnum<RouletteBetDescription> rouletteBetDescriptions, RouletteConfig rouletteConfig, ReadOnlyEnum<BattlePassDescription> battlePassDescriptions, ReadOnlyEnum<BattlePassRandomItemDescription> battlePassRandomItems, SectorCenterConfig sectorCenterConfig, ReadOnlyEnum<SectorDescription> sectorDescriptions, SecurityAlarmConfig securityAlarmConfig, ReadOnlyEnum<SecurityPanelDescription> securityPanels, SerializationConfig serializationConfig, ReadOnlyEnum<SettlementBuildingDescription> settlementBuildingDescriptions, SettlementNameConfig settlementNameConfig, ReadOnlyEnum<ShelvingDescription> shelvingDescriptions, ReadOnlyEnum<ShelvingSlotDescription> shelvingSlots, ReadOnlyEnum<ShopPackDescription> shopPackDescriptions, SkeletonConfig skeletonConfig, SkeletonHitBoxConfig skeletonHitBoxConfig, ReadOnlyEnum<SteamCurrencyDescription> steamCurrencies, ReadOnlyEnum<SteamLanguageDescription> steamLanguages, ReadOnlyEnum<SteeringRackCarUpgradeDescription> steeringRackCarUpgradeDescriptions, StopRoomByPlayersCountConfig stopRoomByPlayersCountConfig, ReadOnlyEnum<StorageDescription> storageDescriptions, ReadOnlyEnum<StorageSlotDescription> storageSlots, SuicideConfig suicideConfig, SurrenderCommandConfig surrenderCommandConfig, SurrenderConfig surrenderConfig, ReadOnlyEnum<SuspensionCarUpgradeDescription> suspensionCarUpgradeDescriptions, TattooGradeConfig tattooGradeConfig, ReadOnlyEnum<TattooDescription> tattoos, ReadOnlyEnum<ThrowableItemDescription> throwableItemDescriptions, ReadOnlyEnum<ThrowableItemTypeDescription> throwableItemTypeDescriptions, ReadOnlyEnum<TierDescription> tierDescriptions, ReadOnlyEnum<TimeEffectDescription> timeEffectDescriptions, ReadOnlyEnum<TimeEffectTypeDescription> timeEffectTypeDescriptions, TraderConfig traderConfig, TraderInventoryConfig traderInventoryConfig, ReadOnlyEnum<TraderInventoryDescription> traderInventoryDescriptions, ReadOnlyEnum<TransactionDescription> transactions, ReadOnlyEnum<TransactionTierDescription> transactionTiers, ReadOnlyEnum<TrunkInventoryCarUpgradeDescription> trunkInventoryCarUpgradeDescriptions, ReadOnlyEnum<TrunkCargoInventoryCarUpgradeDescription> trunkCargoInventoryCarUpgradeDescriptions, ReadOnlyEnum<TurbochargerCarUpgradeDescription> turbochargerCarUpgradeDescriptions, UnlockSafeDoorConfig unlockSafeDoorConfig, ReadOnlyEnum<UsableItemDescription> usableItemDescriptions, ReadOnlyEnum<UsableItemTypeDescription> usableItemTypeDescriptions, ReadOnlyEnum<VehicleCollidersDescription> vehicleCollidersDescriptions, VehicleConfig vehicleConfig, ReadOnlyEnum<VehicleDrownPointsDescription> vehicleDrownPointsDescriptions, ReadOnlyEnum<VehicleEngineDescription> vehicleEngineDescriptions, ReadOnlyEnum<VehicleInteractDescription> vehicleInteractDescriptions, ReadOnlyEnum<VehicleSeatsDescription> vehicleSeatsDescriptions, VehicleSpawnConfig vehicleSpawnConfig, ReadOnlyEnum<VehicleSpawnPointDescription> vehicleSpawnPoints, ReadOnlyEnum<VehicleSuspensionDescription> vehicleSuspensionDescriptions, ReadOnlyEnum<VehicleTrunkInventorySettingsDescription> vehicleTrunkInventorySettingsDescriptions, VendorTreeConfig vendorTreeConfig, ReadOnlyEnum<VendorTreeNodeDescription> vendorTreeNodes, ReadOnlyEnum<VideoCardDescription> videoCardDescriptions, ReadOnlyEnum<VigilantNpcDescription> vigilantNpcs, VipConfig vipConfig, ReadOnlyEnum<VipTariffDescription> vipTariffDescriptions, WantedPointsConfig wantedPointsConfig, ReadOnlyEnum<WeaponAimCameraDescription> weaponAimCameraDescriptions, ReadOnlyEnum<WeaponAimModeDescription> weaponAimModeDescriptions, ReadOnlyEnum<WeaponBaseDescription> weaponBaseDescriptions, ReadOnlyEnum<WeaponCharacterSpeedDescription> weaponCharacterSpeedDescriptions, ReadOnlyEnum<WeaponDescription> weaponDescriptions, ReadOnlyEnum<WeaponReloadTypeDescription> weaponReloadTypeDescriptions, ReadOnlyEnum<WeaponShotPatternDescription> weaponShotPatternDescriptions, ReadOnlyEnum<WeaponSkinDescription> weaponSkinDescriptions, ReadOnlyEnum<WeaponSpreadDescription> weaponSpreadDescriptions)
	{
	}
}
