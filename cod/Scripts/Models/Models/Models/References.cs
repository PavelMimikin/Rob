using System.Runtime.CompilerServices;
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

namespace Models.Models
{
	[BinarySerializable]
	public class References
	{
		[CompilerGenerated]
		private readonly ReadOnlyEnum<AchievementDescription> _003CAchievementDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AfkConfig _003CAfkConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AimConfig _003CAimConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AlarmCameraConfig _003CAlarmCameraConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<AlarmCarUpgradeDescription> _003CAlarmCarUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<AmmoDescription> _003CAmmoDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterAnimatorConfig _003CAnimatorConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ArmorConfig _003CArmorConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ArmorDescription> _003CArmorDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ArrestConfig _003CArrestConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<BanReasonDescription> _003CBanReasons_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<BarterRecipeDescription> _003CBarterRecipes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<BarterTraderDescription> _003CBarterTraders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterConfig _003CBattleCharacterConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterStaminaConfig _003CBattleCharacterStaminaConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleDistancesConfig _003CBattleDistancesConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleModeConfig _003CBattleModeConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<BattleModeDescription> _003CBattleModes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<BattlePartyFilterDescription> _003CBattlePartyFilters_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<BattlePartyModeDescription> _003CBattlePartyModes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassConfig _003CBattlePassConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<BattleSettingsDescription> _003CBattleSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleSettingsConfig _003CBattleSettingsConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleWorldConfig _003CBattleWorldConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BecomeRobberConfig _003CBecomeRobberConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<BillOfSaleDescription> _003CBillOfSaleDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BollardConfig _003CBollardConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<BoltCutterDescription> _003CBoltCutterDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreachConfig _003CBreachConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<BreakableColliderDescription> _003CBreakableColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<BreakableCollidersResetConfig> _003CBreakableCollidersResetConfigs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BribeConfig _003CBribeConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuilderKinematicObjectsControllerConfig _003CBuilderKinematicObjectsControllerConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<BuilderLootDescription> _003CBuilderLoots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingConfig _003CBuildingConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingLootConfig _003CBuildingLootConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<BuildingTypeDescription> _003CBuildingTypes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CarBonnetToTrunkCollisionDescription> _003CCarBonnetToTrunkCollisionDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CarBurnoutDescription> _003CCarBurnoutDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarConfig _003CCarConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CarDescription> _003CCarDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoChargeWorkbenchDescription> _003CCargoChargeWorkbenches_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeDescription> _003CCargoChargeWorkbenchSpeedupUpgrades_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> _003CCargoChargeWorkbenchSpeedupUpgradeSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> _003CCargoChargeWorkbenchSpeedupUpgradeSlotTypes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> _003CCargoChargeWorkbenchTypes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoConfig _003CCargoConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoExchangerConfig _003CCargoExchangerConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoExchangerDescription> _003CCargoExchangers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> _003CCargoExchangeWorkbenchAdditionalSlotUpgrades_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoExchangeWorkbenchDescription> _003CCargoExchangeWorkbenches_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoExchangeWorkbenchSpeedupUpgradeDescription> _003CCargoExchangeWorkbenchSpeedupUpgrades_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoExchangeWorkbenchUpgradeDescription> _003CCargoExchangeWorkbenchUpgrades_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryConfig _003CCargoInventoryConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoProductionWorkbenchDescription> _003CCargoProductionWorkbenchDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoProductionWorkbenchRecipeDescription> _003CCargoProductionWorkbenchRecipeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeDescription> _003CCargoProductionWorkbenchResultWeightsUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> _003CCargoProductionWorkbenchResultWeightsUpgradeSlotDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> _003CCargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoDescription> _003CCargos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoSellerDescription> _003CCargoSellers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> _003CCargoOpenWorkbenchAdditionalSlotUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription> _003CCargoOpenWorkbenchAdditionalSlotUpgradeSlotsDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoOpenWorkbenchConfig _003CCargoOpenWorkbenchConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoOpenWorkbenchDescription> _003CCargoOpenWorkbenchDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeDescription> _003CCargoOpenWorkbenchSpeedupUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> _003CCargoOpenWorkbenchSpeedupUpgradeSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> _003CCargoOpenWorkbenchSpeedupUpgradeSlotTypes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoWorkbenchTypeDescription> _003CCargoOpenWorkbenchTypeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CargoOpenWorkbenchUpgradeDescription> _003CCargoOpenWorkbenchUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoWorkbenchTypeConfig _003CCargoWorkbenchTypeConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CarHandlingDescription> _003CCarHandlingDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CarInteractionPointsDescription> _003CCarInteractionPointsDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CarPhysicsDescription> _003CCarPhysicsDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CarPhysicsDragDescription> _003CCarPhysicsDragDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarRentConfig _003CCarRentConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CarSlotDescription> _003CCarSlotDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CarSteeringDescription> _003CCarSteeringDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarStuckSurfaceConfig _003CCarStuckSurfaceConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CarTireFrictionDescription> _003CCarTireFrictionDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarTransmissionConfig _003CCarTransmissionConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CarTransmissionDescription> _003CCarTransmissionDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CarTrunkDescription> _003CCarTrunkDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarUpgradeConfig _003CCarUpgradeConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CarUpgradesDescription> _003CCarUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarVsCarBonnetToTrunkCollisionConfig _003CCarVsCarBonnetToTrunkCollisionConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarVsCharacterCollisionKnockdownConfig _003CCarVsCharacterCollisionKnockdownConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CarWheelsBaseDescription> _003CCarWheelsBaseDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CashConfig _003CCashConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PoopPileConfig _003CPoopPileConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterBagDescription> _003CCharacterBags_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterBeardDescription> _003CCharacterBeards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterBodyDescription> _003CCharacterBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterEyeColorDescription> _003CCharacterEyeColors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterFBodyDescription> _003CCharacterFBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterFHairDescription> _003CCharacterFHairs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterFHeadDescription> _003CCharacterFHeads_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterFMakeupEyeColorDescription> _003CCharacterFMakeupEyeColors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterFMakeupLipColorDescription> _003CCharacterFMakeupLipColors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterFMakeupDescription> _003CCharacterFMakeups_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterFMarkDescription> _003CCharacterFMarks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterHairColorDescription> _003CCharacterHairColors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterHairDescription> _003CCharacterHairs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterHeadDescription> _003CCharacterHeads_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterImmuneStateConfig _003CCharacterImmuneStateConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterInterruptionConfig _003CCharacterInterruptionConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterKeychainDescription> _003CCharacterKeychains_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterMarkDescription> _003CCharacterMarks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterMaskDescription> _003CCharacterMasks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CharacterSkinColorDescription> _003CCharacterSkinColors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ChargedCargoCollectRewardDescription> _003CChargedCargoCollectRewards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChatConfig _003CChatConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CityConfig _003CCityConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanAnnouncementConfig _003CClanAnnouncementConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleAuctionConfig _003CClanBattleAuctionConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ClanBattleCompetitorsTeamsSizeDescription> _003CClanBattleCompetitorsTeamsSizes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleConfig _003CClanBattleConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ClanBattleTierDescription> _003CClanBattleTiers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanConfig _003CClanConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ClanConquestObjectTypeDescription> _003CClanConquestObjectTypes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ClanEmblemDescription> _003CClanEmblemDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ClanInviteSlotDescription> _003CClanInviteSlotDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ClanLanguageDescription> _003CClanLanguageDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ClanLogSlotDescription> _003CClanLogSlotDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ClanMemberSlotDescription> _003CClanMemberSlotDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ClanRankDescription> _003CClanRankDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanLogsConfig _003CClanLogsConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanNameConfig _003CClanNameConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<UserClanRequestSlotDescription> _003CUserClanRequestSlotDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanSearchConfig _003CClanSearchConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanTagConfig _003CClanTagConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanTransactionCoinsConfig _003CClanTransactionCoinsConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CloseSafeDoorConfig _003CCloseSafeDoorConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CoinsAccessConfig _003CCoinsAccessConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CollectionConfig _003CCollectionConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CollectionDescription> _003CCollectionDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CollectionTableDescription> _003CCollectionTables_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CollectionTableSlotDescription> _003CCollectionTableSlotDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CollectionTableUpgradeSlotDescription> _003CCollectionTableUpgradeSlotDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CompoundWallDescription> _003CCompoundWallDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ContainerDrillDescription> _003CContainerDrillDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ContainerDescription> _003CContainers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ContainerTypeDescription> _003CContainerTypes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ContentConfig _003CContentConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CopConfig _003CCopConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CopCustomizeDescription> _003CCopCustomizeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CopPresetDescription> _003CCopPresets_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CryptoCoinsPackDescription> _003CCryptoCoinsPacks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CryptoWorkbenchConfig _003CCryptoWorkbenchConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CryptoWorkbenchEfficiencyUpgradeDescription> _003CCryptoWorkbenchEfficiencyUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CryptoWorkbenchDescription> _003CCryptoWorkbenchDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CryptoWorkbenchSpeedupUpgradeDescription> _003CCryptoWorkbenchSpeedupUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CumulativeCargoDescription> _003CCumulativeCargos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CumulativeChargerConfig _003CCumulativeChargerConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CumulativeChargerDescription> _003CCumulativeChargers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CumulativeItemDescription> _003CCumulativeItems_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<CumulativeItemTypeDescription> _003CCumulativeItemTypes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CurrencyExchangeConfig _003CCurrencyExchangeConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CustomizationConfig _003CCustomizationConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<DamageZoneEffectDescription> _003CDamageZoneEffects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DebtConfig _003CDebtConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<DefenseBlockDefenseModuleDescription> _003CDefenseBlockDefenseModules_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<DefenseBlockDescription> _003CDefenseBlocks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<DefenseBlockSpecialModuleDescription> _003CDefenseBlockSpecialModules_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<DefenseBlockSpecialModuleTypeDescription> _003CDefenseBlockSpecialModuleTypes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DetentionPointsConfig _003CDetentionPointsConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DetentionPointsActionTypeConfig _003CDetentionPointsActionTypeConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<DetentionPointsActionTypeDescription> _003CDetentionPointsActionTypes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<DoorDescription> _003CDoors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<DirtyingLevelSettings> _003CDirtyingLevelSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DrillConfig _003CDrillConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<EcuCarUpgradeDescription> _003CEcuCarUpgrades_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<EmotionBlendTreeDescription> _003CEmotionBlendTrees_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<EmotionDescription> _003CEmotions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<EngineCoolingCarUpgradeDescription> _003CEngineCoolingCarUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EvictConfig _003CEvictConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterLaunderingConfig _003CCharacterLaunderingConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly FallDamageConfig _003CFallDamageConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<FirstAidCabinetDescription> _003CFirstAidCabinetDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<FirstAidCabinetSlotDescription> _003CFirstAidCabinetSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly FirstAidCabinetConfig _003CFirstAidCabinetConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<GrandHeistDescription> _003CGrandHeists_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<GrenadeDescription> _003CGrenadeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<HealItemDescription> _003CHealItemDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<HelicopterChassisDescription> _003CHelicopterChassisDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterConfig _003CHelicopterConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<HelicopterDescription> _003CHelicopterDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<HelicopterHandlingDescription> _003CHelicopterHandlingDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<HelicopterInteractionPointsDescription> _003CHelicopterInteractionPointsDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<HelicopterPhysicsDescription> _003CHelicopterPhysicsDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterReplicationConfig _003CHelicopterReplicationConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<HelicopterRotorsDescription> _003CHelicopterRotorsDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<HelicopterSlotDescription> _003CHelicopterSlotDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<HelicopterTrunkDescription> _003CHelicopterTrunkDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<HelicopterWheelsBaseDescription> _003CHelicopterWheelsBaseDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<HideObjectDescription> _003CHideObjects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HoldingCellConfig _003CHoldingCellConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<HornCarUpgradeDescription> _003CHornCarUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ImprisonmentYearsConfig _003CImprisonmentYearsConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<InventoryCellsSizeDescription> _003CInventoryCellsSizes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryItemCellsSize _003CInventoryItemCellsSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<InventoryItemDescription> _003CInventoryItemDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<InventoryItemSellPriceModifier> _003CInventoryItemSellPriceModifiers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<InventoryItemsPriceDescription> _003CInventoryItemsPrices_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventorySizeConfig _003CInventorySizeConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly KnockdownStateConfig _003CKnockdownStateConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationCharacterSlotsDescription> _003CLocationCharacterSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationReplicationGridDescription> _003CLocationReplicationGrids_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LootConfig _003CLootConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LootNodeConfig _003CLootNodeConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LootNodeDescription> _003CLootNodes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LootNodeLootDescription> _003CLootNodeLoots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LootNotificationConfig _003CLootNotificationConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LootObjectCollidersDescription> _003CLootObjectColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LootObjectItemDescription> _003CLootObjectItems_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LootTriggerConfig _003CLootTriggerConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MailConfig _003CMailConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<MailDescription> _003CMailDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<MainBuildingDescription> _003CMainBuildingDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<MainBuildingDoorSlotDescription> _003CMainBuildingDoorSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<MainBuildingPlotWaterZoneSlotDescription> _003CMainBuildingPlotWaterZoneSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<MainBuildingWindowBlindsSlotDescription> _003CMainBuildingWindowBlindsSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MainMenuExitConfig _003CMainMenuExitConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MeleeAttackConfig _003CMeleeAttackConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<MetalDetectorDescription> _003CMetalDetectors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MinimapConfig _003CMinimapConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MonetizationConfig _003CMonetizationConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MoneyWorkbenchBonusConfig _003CMoneyWorkbenchBonusConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<MoneyWorkbenchDescription> _003CMoneyWorkbenchDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<MoneyWorkbenchSpeedupUpgradeDescription> _003CMoneyWorkbenchSpeedupUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<MoneyWorkbenchUpgradeDescription> _003CMoneyWorkbenchUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly NicknameConfig _003CNicknameConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<NitroCarUpgradeDescription> _003CNitroCarUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly NPCConfig _003CNpcConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<NPCDescription> _003CNpcs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<OutbuildingDescription> _003COutbuildingDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OwnedSettlementConfig _003COwnedSettlementConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PartyConfig _003CPartyConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PersonalDisconnectTimerConfig _003CPersonalDisconnectTimerConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PersonalRepositoryConfig _003CPersonalRepositoryConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PhysicsCameraDescription> _003CPhysicsCameras_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PhysicsCapsuleDescription> _003CPhysicsCapsules_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsMaterialConfig _003CPhysicsMaterialConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PhysicsMetalDetectorDescription> _003CPhysicsMetalDetectors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PlayerRoleDescription> _003CPlayerRoleDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerRolesConfig _003CPlayerRolesConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> _003CPlotBuildingCargoWorkbenchSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotBuildingConfig _003CPlotBuildingConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PlotBuildingDecoderDescription> _003CPlotBuildingDecoderDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PlotBuildingDefenseSettingsDescription> _003CPlotBuildingDefenseSettingDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PlotCarSlotDescription> _003CPlotCarSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PlotContainerDescription> _003CPlotContainerDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PlotContainerContextDescription> _003CPlotContainerContextDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotLootConfig _003CPlotLootConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotSpotConfig _003CPlotSpotConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PocketSlotDescription> _003CPocketSlotDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PointOfInterestConfig _003CPointOfInterestConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PointOfInterestDescription> _003CPointOfInterestDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PoliceBadgeDescription> _003CPoliceBadges_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PoliceBadgeRepositoryConfig _003CPoliceBadgeRepositoryConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PoliceCarTrunkDescription> _003CPoliceCarTrunkDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<PoliceRadioCarUpgradeDescription> _003CPoliceRadioCarUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RandomStaticGeometryConfig _003CRandomStaticGeometryConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmConfig _003CRealmConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmNamesConfig _003CRealmNamesConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmTiersConfig _003CRealmTiersConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmVersionedDescriptionValues _003CRealmVersions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<RegionClusterDescription> _003CRegionClusters_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ReliableNotificationDescription> _003CReliableNotifications_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReportConfig _003CReportConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ReportReasonDescription> _003CReportReasons_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<RestoreArmorDescription> _003CRestoreArmorDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<RobberAuthorityLevelDescription> _003CRobberAuthorityLevels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RobberAuthorityPointsConfig _003CRobberAuthorityPointsConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RouletteBetOddsConfig _003CRouletteBetOddsConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<RouletteChipDescription> _003CRouletteChipDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<RoulettePhaseDescription> _003CRoulettePhaseDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<RouletteBetDescription> _003CRouletteBetDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RouletteConfig _003CRouletteConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<BattlePassDescription> _003CBattlePassDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<BattlePassRandomItemDescription> _003CBattlePassRandomItems_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SectorCenterConfig _003CSectorCenterConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<SectorDescription> _003CSectorDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SecurityAlarmConfig _003CSecurityAlarmConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<SecurityPanelDescription> _003CSecurityPanels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SerializationConfig _003CSerializationConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<SettlementBuildingDescription> _003CSettlementBuildingDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SettlementNameConfig _003CSettlementNameConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ShelvingDescription> _003CShelvingDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ShelvingSlotDescription> _003CShelvingSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ShopPackDescription> _003CShopPackDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkeletonConfig _003CSkeletonConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkeletonHitBoxConfig _003CSkeletonHitBoxConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<SteamCurrencyDescription> _003CSteamCurrencies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<SteamLanguageDescription> _003CSteamLanguages_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<SteeringRackCarUpgradeDescription> _003CSteeringRackCarUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly StopRoomByPlayersCountConfig _003CStopRoomByPlayersCountConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<StorageDescription> _003CStorageDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<StorageSlotDescription> _003CStorageSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SuicideConfig _003CSuicideConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SurrenderCommandConfig _003CSurrenderCommandConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SurrenderConfig _003CSurrenderConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<SuspensionCarUpgradeDescription> _003CSuspensionCarUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TattooGradeConfig _003CTattooGradeConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<TattooDescription> _003CTattoos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ThrowableItemDescription> _003CThrowableItemDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<ThrowableItemTypeDescription> _003CThrowableItemTypeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<TierDescription> _003CTierDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<TimeEffectDescription> _003CTimeEffectDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<TimeEffectTypeDescription> _003CTimeEffectTypeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TraderConfig _003CTraderConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TraderInventoryConfig _003CTraderInventoryConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<TraderInventoryDescription> _003CTraderInventoryDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<TransactionDescription> _003CTransactions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<TransactionTierDescription> _003CTransactionTiers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<TrunkInventoryCarUpgradeDescription> _003CTrunkInventoryCarUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<TrunkCargoInventoryCarUpgradeDescription> _003CTrunkCargoInventoryCarUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<TurbochargerCarUpgradeDescription> _003CTurbochargerCarUpgradeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnlockSafeDoorConfig _003CUnlockSafeDoorConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<UsableItemDescription> _003CUsableItemDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<UsableItemTypeDescription> _003CUsableItemTypeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<VehicleCollidersDescription> _003CVehicleCollidersDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleConfig _003CVehicleConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<VehicleDrownPointsDescription> _003CVehicleDrownPointsDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<VehicleEngineDescription> _003CVehicleEngineDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<VehicleInteractDescription> _003CVehicleInteractDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<VehicleSeatsDescription> _003CVehicleSeatsDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleSpawnConfig _003CVehicleSpawnConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<VehicleSpawnPointDescription> _003CVehicleSpawnPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<VehicleSuspensionDescription> _003CVehicleSuspensionDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<VehicleTrunkInventorySettingsDescription> _003CVehicleTrunkInventorySettingsDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VendorTreeConfig _003CVendorTreeConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<VendorTreeNodeDescription> _003CVendorTreeNodes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<VideoCardDescription> _003CVideoCardDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<VigilantNpcDescription> _003CVigilantNpcs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VipConfig _003CVipConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<VipTariffDescription> _003CVipTariffDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WantedPointsConfig _003CWantedPointsConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<WeaponAimCameraDescription> _003CWeaponAimCameraDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<WeaponAimModeDescription> _003CWeaponAimModeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<WeaponBaseDescription> _003CWeaponBaseDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<WeaponCharacterSpeedDescription> _003CWeaponCharacterSpeedDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<WeaponDescription> _003CWeaponDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<WeaponReloadTypeDescription> _003CWeaponReloadTypeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<WeaponShotPatternDescription> _003CWeaponShotPatternDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<WeaponSkinDescription> _003CWeaponSkinDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<WeaponSpreadDescription> _003CWeaponSpreadDescriptions_003Ek__BackingField;

		public ReadOnlyEnum<AchievementDescription> AchievementDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CAchievementDescriptions_003Ek__BackingField;
			}
		}

		public AfkConfig AfkConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CAfkConfig_003Ek__BackingField;
			}
		}

		public AimConfig AimConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CAimConfig_003Ek__BackingField;
			}
		}

		public AlarmCameraConfig AlarmCameraConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CAlarmCameraConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<AlarmCarUpgradeDescription> AlarmCarUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CAlarmCarUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<AmmoDescription> AmmoDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CAmmoDescriptions_003Ek__BackingField;
			}
		}

		public BattleCharacterAnimatorConfig AnimatorConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CAnimatorConfig_003Ek__BackingField;
			}
		}

		public ArmorConfig ArmorConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CArmorConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ArmorDescription> ArmorDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CArmorDescriptions_003Ek__BackingField;
			}
		}

		public ArrestConfig ArrestConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<BanReasonDescription> BanReasons
		{
			[CompilerGenerated]
			get
			{
				return _003CBanReasons_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<BarterRecipeDescription> BarterRecipes
		{
			[CompilerGenerated]
			get
			{
				return _003CBarterRecipes_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<BarterTraderDescription> BarterTraders
		{
			[CompilerGenerated]
			get
			{
				return _003CBarterTraders_003Ek__BackingField;
			}
		}

		public BattleCharacterConfig BattleCharacterConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleCharacterConfig_003Ek__BackingField;
			}
		}

		public BattleCharacterStaminaConfig BattleCharacterStaminaConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleCharacterStaminaConfig_003Ek__BackingField;
			}
		}

		public BattleDistancesConfig BattleDistancesConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleDistancesConfig_003Ek__BackingField;
			}
		}

		public BattleModeConfig BattleModeConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleModeConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<BattleModeDescription> BattleModes
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleModes_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<BattlePartyFilterDescription> BattlePartyFilters
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePartyFilters_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<BattlePartyModeDescription> BattlePartyModes
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePartyModes_003Ek__BackingField;
			}
		}

		public BattlePassConfig BattlePassConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePassConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<BattleSettingsDescription> BattleSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleSettings_003Ek__BackingField;
			}
		}

		public BattleSettingsConfig BattleSettingsConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleSettingsConfig_003Ek__BackingField;
			}
		}

		public BattleWorldConfig BattleWorldConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleWorldConfig_003Ek__BackingField;
			}
		}

		public BecomeRobberConfig BecomeRobberConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CBecomeRobberConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<BillOfSaleDescription> BillOfSaleDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CBillOfSaleDescriptions_003Ek__BackingField;
			}
		}

		public BollardConfig BollardConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CBollardConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<BoltCutterDescription> BoltCutterDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CBoltCutterDescriptions_003Ek__BackingField;
			}
		}

		public BreachConfig BreachConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CBreachConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<BreakableColliderDescription> BreakableColliders
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakableColliders_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<BreakableCollidersResetConfig> BreakableCollidersResetConfigs
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakableCollidersResetConfigs_003Ek__BackingField;
			}
		}

		public BribeConfig BribeConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CBribeConfig_003Ek__BackingField;
			}
		}

		public BuilderKinematicObjectsControllerConfig BuilderKinematicObjectsControllerConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CBuilderKinematicObjectsControllerConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<BuilderLootDescription> BuilderLoots
		{
			[CompilerGenerated]
			get
			{
				return _003CBuilderLoots_003Ek__BackingField;
			}
		}

		public BuildingConfig BuildingConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CBuildingConfig_003Ek__BackingField;
			}
		}

		public BuildingLootConfig BuildingLootConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CBuildingLootConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<BuildingTypeDescription> BuildingTypes
		{
			[CompilerGenerated]
			get
			{
				return _003CBuildingTypes_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CarBonnetToTrunkCollisionDescription> CarBonnetToTrunkCollisionDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCarBonnetToTrunkCollisionDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CarBurnoutDescription> CarBurnoutDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCarBurnoutDescriptions_003Ek__BackingField;
			}
		}

		public CarConfig CarConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCarConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CarDescription> CarDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCarDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoChargeWorkbenchDescription> CargoChargeWorkbenches
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenches_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeDescription> CargoChargeWorkbenchSpeedupUpgrades
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenchSpeedupUpgrades_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> CargoChargeWorkbenchSpeedupUpgradeSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenchSpeedupUpgradeSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> CargoChargeWorkbenchSpeedupUpgradeSlotTypes
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenchSpeedupUpgradeSlotTypes_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypes
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenchTypes_003Ek__BackingField;
			}
		}

		public CargoConfig CargoConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoConfig_003Ek__BackingField;
			}
		}

		public CargoExchangerConfig CargoExchangerConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangerConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoExchangerDescription> CargoExchangers
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangers_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> CargoExchangeWorkbenchAdditionalSlotUpgrades
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeWorkbenchAdditionalSlotUpgrades_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoExchangeWorkbenchDescription> CargoExchangeWorkbenches
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeWorkbenches_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoExchangeWorkbenchSpeedupUpgradeDescription> CargoExchangeWorkbenchSpeedupUpgrades
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeWorkbenchSpeedupUpgrades_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoExchangeWorkbenchUpgradeDescription> CargoExchangeWorkbenchUpgrades
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeWorkbenchUpgrades_003Ek__BackingField;
			}
		}

		public CargoInventoryConfig CargoInventoryConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoInventoryConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoProductionWorkbenchRecipeDescription> CargoProductionWorkbenchRecipeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchRecipeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeDescription> CargoProductionWorkbenchResultWeightsUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchResultWeightsUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> CargoProductionWorkbenchResultWeightsUpgradeSlotDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchResultWeightsUpgradeSlotDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoDescription> Cargos
		{
			[CompilerGenerated]
			get
			{
				return _003CCargos_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoSellerDescription> CargoSellers
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoSellers_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> CargoOpenWorkbenchAdditionalSlotUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoOpenWorkbenchAdditionalSlotUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription> CargoOpenWorkbenchAdditionalSlotUpgradeSlotsDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoOpenWorkbenchAdditionalSlotUpgradeSlotsDescriptions_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchConfig CargoOpenWorkbenchConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoOpenWorkbenchConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoOpenWorkbenchDescription> CargoOpenWorkbenchDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoOpenWorkbenchDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeDescription> CargoOpenWorkbenchSpeedupUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoOpenWorkbenchSpeedupUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> CargoOpenWorkbenchSpeedupUpgradeSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoOpenWorkbenchSpeedupUpgradeSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> CargoOpenWorkbenchSpeedupUpgradeSlotTypes
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoOpenWorkbenchSpeedupUpgradeSlotTypes_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoOpenWorkbenchTypeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoOpenWorkbenchTypeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CargoOpenWorkbenchUpgradeDescription> CargoOpenWorkbenchUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoOpenWorkbenchUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public CargoWorkbenchTypeConfig CargoWorkbenchTypeConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoWorkbenchTypeConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CarHandlingDescription> CarHandlingDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCarHandlingDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CarInteractionPointsDescription> CarInteractionPointsDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCarInteractionPointsDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CarPhysicsDescription> CarPhysicsDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCarPhysicsDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CarPhysicsDragDescription> CarPhysicsDragDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCarPhysicsDragDescriptions_003Ek__BackingField;
			}
		}

		public CarRentConfig CarRentConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCarRentConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CarSlotDescription> CarSlotDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCarSlotDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CarSteeringDescription> CarSteeringDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCarSteeringDescriptions_003Ek__BackingField;
			}
		}

		public CarStuckSurfaceConfig CarStuckSurfaceConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCarStuckSurfaceConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CarTireFrictionDescription> CarTireFrictionDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCarTireFrictionDescriptions_003Ek__BackingField;
			}
		}

		public CarTransmissionConfig CarTransmissionConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCarTransmissionConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CarTransmissionDescription> CarTransmissionDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCarTransmissionDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CarTrunkDescription> CarTrunkDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCarTrunkDescriptions_003Ek__BackingField;
			}
		}

		public CarUpgradeConfig CarUpgradeConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCarUpgradeConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CarUpgradesDescription> CarUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCarUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public CarVsCarBonnetToTrunkCollisionConfig CarVsCarBonnetToTrunkCollisionConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCarVsCarBonnetToTrunkCollisionConfig_003Ek__BackingField;
			}
		}

		public CarVsCharacterCollisionKnockdownConfig CarVsCharacterCollisionKnockdownConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCarVsCharacterCollisionKnockdownConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CarWheelsBaseDescription> CarWheelsBaseDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCarWheelsBaseDescriptions_003Ek__BackingField;
			}
		}

		public CashConfig CashConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCashConfig_003Ek__BackingField;
			}
		}

		public PoopPileConfig PoopPileConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CPoopPileConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterBagDescription> CharacterBags
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterBags_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterBeardDescription> CharacterBeards
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterBeards_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterBodyDescription> CharacterBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterBodies_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterEyeColorDescription> CharacterEyeColors
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterEyeColors_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterFBodyDescription> CharacterFBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterFBodies_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterFHairDescription> CharacterFHairs
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterFHairs_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterFHeadDescription> CharacterFHeads
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterFHeads_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterFMakeupEyeColorDescription> CharacterFMakeupEyeColors
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterFMakeupEyeColors_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterFMakeupLipColorDescription> CharacterFMakeupLipColors
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterFMakeupLipColors_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterFMakeupDescription> CharacterFMakeups
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterFMakeups_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterFMarkDescription> CharacterFMarks
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterFMarks_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterHairColorDescription> CharacterHairColors
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterHairColors_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterHairDescription> CharacterHairs
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterHairs_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterHeadDescription> CharacterHeads
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterHeads_003Ek__BackingField;
			}
		}

		public CharacterImmuneStateConfig CharacterImmuneStateConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterImmuneStateConfig_003Ek__BackingField;
			}
		}

		public CharacterInterruptionConfig CharacterInterruptionConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterInterruptionConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterKeychainDescription> CharacterKeychains
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterKeychains_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterMarkDescription> CharacterMarks
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterMarks_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterMaskDescription> CharacterMasks
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterMasks_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CharacterSkinColorDescription> CharacterSkinColors
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterSkinColors_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ChargedCargoCollectRewardDescription> ChargedCargoCollectRewards
		{
			[CompilerGenerated]
			get
			{
				return _003CChargedCargoCollectRewards_003Ek__BackingField;
			}
		}

		public ChatConfig ChatConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CChatConfig_003Ek__BackingField;
			}
		}

		public CityConfig CityConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCityConfig_003Ek__BackingField;
			}
		}

		public ClanAnnouncementConfig ClanAnnouncementConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CClanAnnouncementConfig_003Ek__BackingField;
			}
		}

		public ClanBattleAuctionConfig ClanBattleAuctionConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleAuctionConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ClanBattleCompetitorsTeamsSizeDescription> ClanBattleCompetitorsTeamsSizes
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleCompetitorsTeamsSizes_003Ek__BackingField;
			}
		}

		public ClanBattleConfig ClanBattleConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ClanBattleTierDescription> ClanBattleTiers
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleTiers_003Ek__BackingField;
			}
		}

		public ClanConfig ClanConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CClanConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ClanConquestObjectTypeDescription> ClanConquestObjectTypes
		{
			[CompilerGenerated]
			get
			{
				return _003CClanConquestObjectTypes_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ClanEmblemDescription> ClanEmblemDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CClanEmblemDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ClanInviteSlotDescription> ClanInviteSlotDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CClanInviteSlotDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ClanLanguageDescription> ClanLanguageDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CClanLanguageDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ClanLogSlotDescription> ClanLogSlotDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CClanLogSlotDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ClanMemberSlotDescription> ClanMemberSlotDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CClanMemberSlotDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ClanRankDescription> ClanRankDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CClanRankDescriptions_003Ek__BackingField;
			}
		}

		public ClanLogsConfig ClanLogsConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CClanLogsConfig_003Ek__BackingField;
			}
		}

		public ClanNameConfig ClanNameConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CClanNameConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<UserClanRequestSlotDescription> UserClanRequestSlotDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CUserClanRequestSlotDescriptions_003Ek__BackingField;
			}
		}

		public ClanSearchConfig ClanSearchConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CClanSearchConfig_003Ek__BackingField;
			}
		}

		public ClanTagConfig ClanTagConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CClanTagConfig_003Ek__BackingField;
			}
		}

		public ClanTransactionCoinsConfig ClanTransactionCoinsConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CClanTransactionCoinsConfig_003Ek__BackingField;
			}
		}

		public CloseSafeDoorConfig CloseSafeDoorConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCloseSafeDoorConfig_003Ek__BackingField;
			}
		}

		public CoinsAccessConfig CoinsAccessConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCoinsAccessConfig_003Ek__BackingField;
			}
		}

		public CollectionConfig CollectionConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CollectionDescription> CollectionDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CollectionTableDescription> CollectionTables
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionTables_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CollectionTableSlotDescription> CollectionTableSlotDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionTableSlotDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CollectionTableUpgradeSlotDescription> CollectionTableUpgradeSlotDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionTableUpgradeSlotDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CompoundWallDescription> CompoundWallDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ContainerDrillDescription> ContainerDrillDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CContainerDrillDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ContainerDescription> Containers
		{
			[CompilerGenerated]
			get
			{
				return _003CContainers_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ContainerTypeDescription> ContainerTypes
		{
			[CompilerGenerated]
			get
			{
				return _003CContainerTypes_003Ek__BackingField;
			}
		}

		public ContentConfig ContentConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CContentConfig_003Ek__BackingField;
			}
		}

		public CopConfig CopConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCopConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CopCustomizeDescription> CopCustomizeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCopCustomizeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CopPresetDescription> CopPresets
		{
			[CompilerGenerated]
			get
			{
				return _003CCopPresets_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CryptoCoinsPackDescription> CryptoCoinsPacks
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsPacks_003Ek__BackingField;
			}
		}

		public CryptoWorkbenchConfig CryptoWorkbenchConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWorkbenchConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CryptoWorkbenchEfficiencyUpgradeDescription> CryptoWorkbenchEfficiencyUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWorkbenchEfficiencyUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CryptoWorkbenchDescription> CryptoWorkbenchDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWorkbenchDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CryptoWorkbenchSpeedupUpgradeDescription> CryptoWorkbenchSpeedupUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWorkbenchSpeedupUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CumulativeCargoDescription> CumulativeCargos
		{
			[CompilerGenerated]
			get
			{
				return _003CCumulativeCargos_003Ek__BackingField;
			}
		}

		public CumulativeChargerConfig CumulativeChargerConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCumulativeChargerConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CumulativeChargerDescription> CumulativeChargers
		{
			[CompilerGenerated]
			get
			{
				return _003CCumulativeChargers_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CumulativeItemDescription> CumulativeItems
		{
			[CompilerGenerated]
			get
			{
				return _003CCumulativeItems_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<CumulativeItemTypeDescription> CumulativeItemTypes
		{
			[CompilerGenerated]
			get
			{
				return _003CCumulativeItemTypes_003Ek__BackingField;
			}
		}

		public CurrencyExchangeConfig CurrencyExchangeConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCurrencyExchangeConfig_003Ek__BackingField;
			}
		}

		public CustomizationConfig CustomizationConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomizationConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffects
		{
			[CompilerGenerated]
			get
			{
				return _003CDamageZoneEffects_003Ek__BackingField;
			}
		}

		public DebtConfig DebtConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CDebtConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<DefenseBlockDefenseModuleDescription> DefenseBlockDefenseModules
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlockDefenseModules_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<DefenseBlockDescription> DefenseBlocks
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlocks_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<DefenseBlockSpecialModuleDescription> DefenseBlockSpecialModules
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlockSpecialModules_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<DefenseBlockSpecialModuleTypeDescription> DefenseBlockSpecialModuleTypes
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlockSpecialModuleTypes_003Ek__BackingField;
			}
		}

		public DetentionPointsConfig DetentionPointsConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CDetentionPointsConfig_003Ek__BackingField;
			}
		}

		public DetentionPointsActionTypeConfig DetentionPointsActionTypeConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CDetentionPointsActionTypeConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<DetentionPointsActionTypeDescription> DetentionPointsActionTypes
		{
			[CompilerGenerated]
			get
			{
				return _003CDetentionPointsActionTypes_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<DoorDescription> Doors
		{
			[CompilerGenerated]
			get
			{
				return _003CDoors_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<DirtyingLevelSettings> DirtyingLevelSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CDirtyingLevelSettings_003Ek__BackingField;
			}
		}

		public DrillConfig DrillConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CDrillConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<EcuCarUpgradeDescription> EcuCarUpgrades
		{
			[CompilerGenerated]
			get
			{
				return _003CEcuCarUpgrades_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<EmotionBlendTreeDescription> EmotionBlendTrees
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotionBlendTrees_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<EmotionDescription> Emotions
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<EngineCoolingCarUpgradeDescription> EngineCoolingCarUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CEngineCoolingCarUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public EvictConfig EvictConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CEvictConfig_003Ek__BackingField;
			}
		}

		public CharacterLaunderingConfig CharacterLaunderingConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterLaunderingConfig_003Ek__BackingField;
			}
		}

		public FallDamageConfig FallDamageConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CFallDamageConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<FirstAidCabinetDescription> FirstAidCabinetDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstAidCabinetDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<FirstAidCabinetSlotDescription> FirstAidCabinetSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstAidCabinetSlots_003Ek__BackingField;
			}
		}

		public FirstAidCabinetConfig FirstAidCabinetConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstAidCabinetConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<GrandHeistDescription> GrandHeists
		{
			[CompilerGenerated]
			get
			{
				return _003CGrandHeists_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<GrenadeDescription> GrenadeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CGrenadeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<HealItemDescription> HealItemDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CHealItemDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<HelicopterChassisDescription> HelicopterChassisDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterChassisDescriptions_003Ek__BackingField;
			}
		}

		public HelicopterConfig HelicopterConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<HelicopterDescription> HelicopterDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<HelicopterHandlingDescription> HelicopterHandlingDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterHandlingDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<HelicopterInteractionPointsDescription> HelicopterInteractionPointsDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterInteractionPointsDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<HelicopterPhysicsDescription> HelicopterPhysicsDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterPhysicsDescriptions_003Ek__BackingField;
			}
		}

		public HelicopterReplicationConfig HelicopterReplicationConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterReplicationConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<HelicopterRotorsDescription> HelicopterRotorsDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterRotorsDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<HelicopterSlotDescription> HelicopterSlotDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterSlotDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<HelicopterTrunkDescription> HelicopterTrunkDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterTrunkDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<HelicopterWheelsBaseDescription> HelicopterWheelsBaseDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterWheelsBaseDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<HideObjectDescription> HideObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CHideObjects_003Ek__BackingField;
			}
		}

		public HoldingCellConfig HoldingCellConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CHoldingCellConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<HornCarUpgradeDescription> HornCarUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CHornCarUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public ImprisonmentYearsConfig ImprisonmentYearsConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CImprisonmentYearsConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<InventoryCellsSizeDescription> InventoryCellsSizes
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryCellsSizes_003Ek__BackingField;
			}
		}

		public InventoryItemCellsSize InventoryItemCellsSize
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryItemCellsSize_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryItemDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<InventoryItemSellPriceModifier> InventoryItemSellPriceModifiers
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryItemSellPriceModifiers_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<InventoryItemsPriceDescription> InventoryItemsPrices
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryItemsPrices_003Ek__BackingField;
			}
		}

		public InventorySizeConfig InventorySizeConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CInventorySizeConfig_003Ek__BackingField;
			}
		}

		public KnockdownStateConfig KnockdownStateConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockdownStateConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationCharacterSlotsDescription> LocationCharacterSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationCharacterSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationReplicationGridDescription> LocationReplicationGrids
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationReplicationGrids_003Ek__BackingField;
			}
		}

		public LootConfig LootConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CLootConfig_003Ek__BackingField;
			}
		}

		public LootNodeConfig LootNodeConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNodeConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LootNodeDescription> LootNodes
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNodes_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LootNodeLootDescription> LootNodeLoots
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNodeLoots_003Ek__BackingField;
			}
		}

		public LootNotificationConfig LootNotificationConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNotificationConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LootObjectCollidersDescription> LootObjectColliders
		{
			[CompilerGenerated]
			get
			{
				return _003CLootObjectColliders_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LootObjectItemDescription> LootObjectItems
		{
			[CompilerGenerated]
			get
			{
				return _003CLootObjectItems_003Ek__BackingField;
			}
		}

		public LootTriggerConfig LootTriggerConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CLootTriggerConfig_003Ek__BackingField;
			}
		}

		public MailConfig MailConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CMailConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<MailDescription> MailDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CMailDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<MainBuildingDescription> MainBuildingDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<MainBuildingDoorSlotDescription> MainBuildingDoorSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingDoorSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<MainBuildingPlotWaterZoneSlotDescription> MainBuildingPlotWaterZoneSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingPlotWaterZoneSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<MainBuildingWindowBlindsSlotDescription> MainBuildingWindowBlindsSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingWindowBlindsSlots_003Ek__BackingField;
			}
		}

		public MainMenuExitConfig MainMenuExitConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CMainMenuExitConfig_003Ek__BackingField;
			}
		}

		public MeleeAttackConfig MeleeAttackConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<MetalDetectorDescription> MetalDetectors
		{
			[CompilerGenerated]
			get
			{
				return _003CMetalDetectors_003Ek__BackingField;
			}
		}

		public MinimapConfig MinimapConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CMinimapConfig_003Ek__BackingField;
			}
		}

		public MonetizationConfig MonetizationConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CMonetizationConfig_003Ek__BackingField;
			}
		}

		public MoneyWorkbenchBonusConfig MoneyWorkbenchBonusConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CMoneyWorkbenchBonusConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<MoneyWorkbenchDescription> MoneyWorkbenchDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CMoneyWorkbenchDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<MoneyWorkbenchSpeedupUpgradeDescription> MoneyWorkbenchSpeedupUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CMoneyWorkbenchSpeedupUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<MoneyWorkbenchUpgradeDescription> MoneyWorkbenchUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CMoneyWorkbenchUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public NicknameConfig NicknameConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CNicknameConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<NitroCarUpgradeDescription> NitroCarUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CNitroCarUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public NPCConfig NpcConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CNpcConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<NPCDescription> Npcs
		{
			[CompilerGenerated]
			get
			{
				return _003CNpcs_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<OutbuildingDescription> OutbuildingDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingDescriptions_003Ek__BackingField;
			}
		}

		public OwnedSettlementConfig OwnedSettlementConfig
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedSettlementConfig_003Ek__BackingField;
			}
		}

		public PartyConfig PartyConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyConfig_003Ek__BackingField;
			}
		}

		public PersonalDisconnectTimerConfig PersonalDisconnectTimerConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CPersonalDisconnectTimerConfig_003Ek__BackingField;
			}
		}

		public PersonalRepositoryConfig PersonalRepositoryConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CPersonalRepositoryConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PhysicsCameraDescription> PhysicsCameras
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsCameras_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PhysicsCapsuleDescription> PhysicsCapsules
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsCapsules_003Ek__BackingField;
			}
		}

		public PhysicsMaterialConfig PhysicsMaterialConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsMaterialConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PhysicsMetalDetectorDescription> PhysicsMetalDetectors
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsMetalDetectors_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerRoleDescriptions_003Ek__BackingField;
			}
		}

		public PlayerRolesConfig PlayerRolesConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerRolesConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> PlotBuildingCargoWorkbenchSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotBuildingCargoWorkbenchSlots_003Ek__BackingField;
			}
		}

		public PlotBuildingConfig PlotBuildingConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotBuildingConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PlotBuildingDecoderDescription> PlotBuildingDecoderDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotBuildingDecoderDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PlotBuildingDefenseSettingsDescription> PlotBuildingDefenseSettingDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotBuildingDefenseSettingDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PlotCarSlotDescription> PlotCarSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotCarSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PlotContainerDescription> PlotContainerDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotContainerDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PlotContainerContextDescription> PlotContainerContextDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotContainerContextDescriptions_003Ek__BackingField;
			}
		}

		public PlotLootConfig PlotLootConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotLootConfig_003Ek__BackingField;
			}
		}

		public PlotSpotConfig PlotSpotConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotSpotConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PocketSlotDescription> PocketSlotDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CPocketSlotDescriptions_003Ek__BackingField;
			}
		}

		public PointOfInterestConfig PointOfInterestConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CPointOfInterestConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PointOfInterestDescription> PointOfInterestDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CPointOfInterestDescription_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PoliceBadgeDescription> PoliceBadges
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceBadges_003Ek__BackingField;
			}
		}

		public PoliceBadgeRepositoryConfig PoliceBadgeRepositoryConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceBadgeRepositoryConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PoliceCarTrunkDescription> PoliceCarTrunkDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceCarTrunkDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<PoliceRadioCarUpgradeDescription> PoliceRadioCarUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceRadioCarUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public RandomStaticGeometryConfig RandomStaticGeometryConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CRandomStaticGeometryConfig_003Ek__BackingField;
			}
		}

		public RealmConfig RealmConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmConfig_003Ek__BackingField;
			}
		}

		public RealmNamesConfig RealmNamesConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmNamesConfig_003Ek__BackingField;
			}
		}

		public RealmTiersConfig RealmTiersConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmTiersConfig_003Ek__BackingField;
			}
		}

		public RealmVersionedDescriptionValues RealmVersions
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmVersions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<RegionClusterDescription> RegionClusters
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionClusters_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ReliableNotificationDescription> ReliableNotifications
		{
			[CompilerGenerated]
			get
			{
				return _003CReliableNotifications_003Ek__BackingField;
			}
		}

		public ReportConfig ReportConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CReportConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ReportReasonDescription> ReportReasons
		{
			[CompilerGenerated]
			get
			{
				return _003CReportReasons_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<RestoreArmorDescription> RestoreArmorDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CRestoreArmorDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<RobberAuthorityLevelDescription> RobberAuthorityLevels
		{
			[CompilerGenerated]
			get
			{
				return _003CRobberAuthorityLevels_003Ek__BackingField;
			}
		}

		public RobberAuthorityPointsConfig RobberAuthorityPointsConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CRobberAuthorityPointsConfig_003Ek__BackingField;
			}
		}

		public RouletteBetOddsConfig RouletteBetOddsConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CRouletteBetOddsConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<RouletteChipDescription> RouletteChipDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CRouletteChipDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<RoulettePhaseDescription> RoulettePhaseDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CRoulettePhaseDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<RouletteBetDescription> RouletteBetDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CRouletteBetDescriptions_003Ek__BackingField;
			}
		}

		public RouletteConfig RouletteConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CRouletteConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<BattlePassDescription> BattlePassDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePassDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<BattlePassRandomItemDescription> BattlePassRandomItems
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePassRandomItems_003Ek__BackingField;
			}
		}

		public SectorCenterConfig SectorCenterConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorCenterConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<SectorDescription> SectorDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorDescriptions_003Ek__BackingField;
			}
		}

		public SecurityAlarmConfig SecurityAlarmConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CSecurityAlarmConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<SecurityPanelDescription> SecurityPanels
		{
			[CompilerGenerated]
			get
			{
				return _003CSecurityPanels_003Ek__BackingField;
			}
		}

		public SerializationConfig SerializationConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CSerializationConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<SettlementBuildingDescription> SettlementBuildingDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementBuildingDescriptions_003Ek__BackingField;
			}
		}

		public SettlementNameConfig SettlementNameConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementNameConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ShelvingDescription> ShelvingDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CShelvingDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ShelvingSlotDescription> ShelvingSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CShelvingSlots_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ShopPackDescription> ShopPackDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CShopPackDescriptions_003Ek__BackingField;
			}
		}

		public SkeletonConfig SkeletonConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CSkeletonConfig_003Ek__BackingField;
			}
		}

		public SkeletonHitBoxConfig SkeletonHitBoxConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CSkeletonHitBoxConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<SteamCurrencyDescription> SteamCurrencies
		{
			[CompilerGenerated]
			get
			{
				return _003CSteamCurrencies_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<SteamLanguageDescription> SteamLanguages
		{
			[CompilerGenerated]
			get
			{
				return _003CSteamLanguages_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<SteeringRackCarUpgradeDescription> SteeringRackCarUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CSteeringRackCarUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public StopRoomByPlayersCountConfig StopRoomByPlayersCountConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CStopRoomByPlayersCountConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<StorageDescription> StorageDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CStorageDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<StorageSlotDescription> StorageSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CStorageSlots_003Ek__BackingField;
			}
		}

		public SuicideConfig SuicideConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CSuicideConfig_003Ek__BackingField;
			}
		}

		public SurrenderCommandConfig SurrenderCommandConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CSurrenderCommandConfig_003Ek__BackingField;
			}
		}

		public SurrenderConfig SurrenderConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CSurrenderConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<SuspensionCarUpgradeDescription> SuspensionCarUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionCarUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public TattooGradeConfig TattooGradeConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CTattooGradeConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<TattooDescription> Tattoos
		{
			[CompilerGenerated]
			get
			{
				return _003CTattoos_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ThrowableItemDescription> ThrowableItemDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CThrowableItemDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<ThrowableItemTypeDescription> ThrowableItemTypeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CThrowableItemTypeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<TierDescription> TierDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CTierDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<TimeEffectDescription> TimeEffectDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CTimeEffectDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<TimeEffectTypeDescription> TimeEffectTypeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CTimeEffectTypeDescriptions_003Ek__BackingField;
			}
		}

		public TraderConfig TraderConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CTraderConfig_003Ek__BackingField;
			}
		}

		public TraderInventoryConfig TraderInventoryConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CTraderInventoryConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<TraderInventoryDescription> TraderInventoryDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CTraderInventoryDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<TransactionDescription> Transactions
		{
			[CompilerGenerated]
			get
			{
				return _003CTransactions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<TransactionTierDescription> TransactionTiers
		{
			[CompilerGenerated]
			get
			{
				return _003CTransactionTiers_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<TrunkInventoryCarUpgradeDescription> TrunkInventoryCarUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkInventoryCarUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<TrunkCargoInventoryCarUpgradeDescription> TrunkCargoInventoryCarUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkCargoInventoryCarUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<TurbochargerCarUpgradeDescription> TurbochargerCarUpgradeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CTurbochargerCarUpgradeDescriptions_003Ek__BackingField;
			}
		}

		public UnlockSafeDoorConfig UnlockSafeDoorConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockSafeDoorConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<UsableItemDescription> UsableItemDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CUsableItemDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<UsableItemTypeDescription> UsableItemTypeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CUsableItemTypeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<VehicleCollidersDescription> VehicleCollidersDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleCollidersDescriptions_003Ek__BackingField;
			}
		}

		public VehicleConfig VehicleConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<VehicleDrownPointsDescription> VehicleDrownPointsDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleDrownPointsDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<VehicleEngineDescription> VehicleEngineDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleEngineDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<VehicleInteractDescription> VehicleInteractDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleInteractDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<VehicleSeatsDescription> VehicleSeatsDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleSeatsDescriptions_003Ek__BackingField;
			}
		}

		public VehicleSpawnConfig VehicleSpawnConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleSpawnConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<VehicleSpawnPointDescription> VehicleSpawnPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleSpawnPoints_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<VehicleSuspensionDescription> VehicleSuspensionDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleSuspensionDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<VehicleTrunkInventorySettingsDescription> VehicleTrunkInventorySettingsDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleTrunkInventorySettingsDescriptions_003Ek__BackingField;
			}
		}

		public VendorTreeConfig VendorTreeConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CVendorTreeConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<VendorTreeNodeDescription> VendorTreeNodes
		{
			[CompilerGenerated]
			get
			{
				return _003CVendorTreeNodes_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<VideoCardDescription> VideoCardDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CVideoCardDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<VigilantNpcDescription> VigilantNpcs
		{
			[CompilerGenerated]
			get
			{
				return _003CVigilantNpcs_003Ek__BackingField;
			}
		}

		public VipConfig VipConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CVipConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<VipTariffDescription> VipTariffDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CVipTariffDescriptions_003Ek__BackingField;
			}
		}

		public WantedPointsConfig WantedPointsConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CWantedPointsConfig_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<WeaponAimCameraDescription> WeaponAimCameraDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponAimCameraDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<WeaponAimModeDescription> WeaponAimModeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponAimModeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<WeaponBaseDescription> WeaponBaseDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponBaseDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<WeaponCharacterSpeedDescription> WeaponCharacterSpeedDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponCharacterSpeedDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<WeaponDescription> WeaponDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<WeaponReloadTypeDescription> WeaponReloadTypeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponReloadTypeDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<WeaponShotPatternDescription> WeaponShotPatternDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponShotPatternDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<WeaponSkinDescription> WeaponSkinDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSkinDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<WeaponSpreadDescription> WeaponSpreadDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSpreadDescriptions_003Ek__BackingField;
			}
		}

		public References(ReadOnlyEnum<AchievementDescription> achievementDescriptions, AfkConfig afkConfig, AimConfig aimConfig, AlarmCameraConfig alarmCameraConfig, ReadOnlyEnum<AlarmCarUpgradeDescription> alarmCarUpgradeDescriptions, ReadOnlyEnum<AmmoDescription> ammoDescriptions, BattleCharacterAnimatorConfig animatorConfig, ArmorConfig armorConfig, ReadOnlyEnum<ArmorDescription> armorDescriptions, ArrestConfig arrestConfig, ReadOnlyEnum<BanReasonDescription> banReasons, ReadOnlyEnum<BarterRecipeDescription> barterRecipes, ReadOnlyEnum<BarterTraderDescription> barterTraders, BattleCharacterConfig battleCharacterConfig, BattleCharacterStaminaConfig battleCharacterStaminaConfig, BattleDistancesConfig battleDistancesConfig, BattleModeConfig battleModeConfig, ReadOnlyEnum<BattleModeDescription> battleModes, ReadOnlyEnum<BattlePartyFilterDescription> battlePartyFilters, ReadOnlyEnum<BattlePartyModeDescription> battlePartyModes, BattlePassConfig battlePassConfig, ReadOnlyEnum<BattleSettingsDescription> battleSettings, BattleSettingsConfig battleSettingsConfig, BattleWorldConfig battleWorldConfig, BecomeRobberConfig becomeRobberConfig, ReadOnlyEnum<BillOfSaleDescription> billOfSaleDescriptions, BollardConfig bollardConfig, ReadOnlyEnum<BoltCutterDescription> boltCutterDescriptions, BreachConfig breachConfig, ReadOnlyEnum<BreakableColliderDescription> breakableColliders, ReadOnlyEnum<BreakableCollidersResetConfig> breakableCollidersResetConfigs, BribeConfig bribeConfig, BuilderKinematicObjectsControllerConfig builderKinematicObjectsControllerConfig, ReadOnlyEnum<BuilderLootDescription> builderLoots, BuildingConfig buildingConfig, BuildingLootConfig buildingLootConfig, ReadOnlyEnum<BuildingTypeDescription> buildingTypes, ReadOnlyEnum<CarBonnetToTrunkCollisionDescription> carBonnetToTrunkCollisionDescriptions, ReadOnlyEnum<CarBurnoutDescription> carBurnoutDescriptions, CarConfig carConfig, ReadOnlyEnum<CarDescription> carDescriptions, ReadOnlyEnum<CargoChargeWorkbenchDescription> cargoChargeWorkbenches, ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeDescription> cargoChargeWorkbenchSpeedupUpgrades, ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> cargoChargeWorkbenchSpeedupUpgradeSlots, ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> cargoChargeWorkbenchSpeedupUpgradeSlotTypes, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> cargoChargeWorkbenchTypes, CargoConfig cargoConfig, CargoExchangerConfig cargoExchangerConfig, ReadOnlyEnum<CargoExchangerDescription> cargoExchangers, ReadOnlyEnum<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> cargoExchangeWorkbenchAdditionalSlotUpgrades, ReadOnlyEnum<CargoExchangeWorkbenchDescription> cargoExchangeWorkbenches, ReadOnlyEnum<CargoExchangeWorkbenchSpeedupUpgradeDescription> cargoExchangeWorkbenchSpeedupUpgrades, ReadOnlyEnum<CargoExchangeWorkbenchUpgradeDescription> cargoExchangeWorkbenchUpgrades, CargoInventoryConfig cargoInventoryConfig, ReadOnlyEnum<CargoProductionWorkbenchDescription> cargoProductionWorkbenchDescriptions, ReadOnlyEnum<CargoProductionWorkbenchRecipeDescription> cargoProductionWorkbenchRecipeDescriptions, ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeDescription> cargoProductionWorkbenchResultWeightsUpgradeDescriptions, ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> cargoProductionWorkbenchResultWeightsUpgradeSlotDescriptions, ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> cargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescriptions, ReadOnlyEnum<CargoDescription> cargos, ReadOnlyEnum<CargoSellerDescription> cargoSellers, ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> cargoOpenWorkbenchAdditionalSlotUpgradeDescriptions, ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription> cargoOpenWorkbenchAdditionalSlotUpgradeSlotsDescriptions, CargoOpenWorkbenchConfig cargoOpenWorkbenchConfig, ReadOnlyEnum<CargoOpenWorkbenchDescription> cargoOpenWorkbenchDescriptions, ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeDescription> cargoOpenWorkbenchSpeedupUpgradeDescriptions, ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> cargoOpenWorkbenchSpeedupUpgradeSlots, ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> cargoOpenWorkbenchSpeedupUpgradeSlotTypes, ReadOnlyEnum<CargoWorkbenchTypeDescription> cargoOpenWorkbenchTypeDescriptions, ReadOnlyEnum<CargoOpenWorkbenchUpgradeDescription> cargoOpenWorkbenchUpgradeDescriptions, CargoWorkbenchTypeConfig cargoWorkbenchTypeConfig, ReadOnlyEnum<CarHandlingDescription> carHandlingDescriptions, ReadOnlyEnum<CarInteractionPointsDescription> carInteractionPointsDescriptions, ReadOnlyEnum<CarPhysicsDescription> carPhysicsDescriptions, ReadOnlyEnum<CarPhysicsDragDescription> carPhysicsDragDescriptions, CarRentConfig carRentConfig, ReadOnlyEnum<CarSlotDescription> carSlotDescriptions, ReadOnlyEnum<CarSteeringDescription> carSteeringDescriptions, CarStuckSurfaceConfig carStuckSurfaceConfig, ReadOnlyEnum<CarTireFrictionDescription> carTireFrictionDescriptions, CarTransmissionConfig carTransmissionConfig, ReadOnlyEnum<CarTransmissionDescription> carTransmissionDescriptions, ReadOnlyEnum<CarTrunkDescription> carTrunkDescriptions, CarUpgradeConfig carUpgradeConfig, ReadOnlyEnum<CarUpgradesDescription> carUpgradeDescriptions, CarVsCarBonnetToTrunkCollisionConfig carVsCarBonnetToTrunkCollisionConfig, CarVsCharacterCollisionKnockdownConfig carVsCharacterCollisionKnockdownConfig, ReadOnlyEnum<CarWheelsBaseDescription> carWheelsBaseDescriptions, CashConfig cashConfig, PoopPileConfig poopPileConfig, ReadOnlyEnum<CharacterBagDescription> characterBags, ReadOnlyEnum<CharacterBeardDescription> characterBeards, ReadOnlyEnum<CharacterBodyDescription> characterBodies, ReadOnlyEnum<CharacterEyeColorDescription> characterEyeColors, ReadOnlyEnum<CharacterFBodyDescription> characterFBodies, ReadOnlyEnum<CharacterFHairDescription> characterFHairs, ReadOnlyEnum<CharacterFHeadDescription> characterFHeads, ReadOnlyEnum<CharacterFMakeupEyeColorDescription> characterFMakeupEyeColors, ReadOnlyEnum<CharacterFMakeupLipColorDescription> characterFMakeupLipColors, ReadOnlyEnum<CharacterFMakeupDescription> characterFMakeups, ReadOnlyEnum<CharacterFMarkDescription> characterFMarks, ReadOnlyEnum<CharacterHairColorDescription> characterHairColors, ReadOnlyEnum<CharacterHairDescription> characterHairs, ReadOnlyEnum<CharacterHeadDescription> characterHeads, CharacterImmuneStateConfig characterImmuneStateConfig, CharacterInterruptionConfig characterInterruptionConfig, ReadOnlyEnum<CharacterKeychainDescription> characterKeychains, ReadOnlyEnum<CharacterMarkDescription> characterMarks, ReadOnlyEnum<CharacterMaskDescription> characterMasks, ReadOnlyEnum<CharacterSkinColorDescription> characterSkinColors, ReadOnlyEnum<ChargedCargoCollectRewardDescription> chargedCargoCollectRewards, ChatConfig chatConfig, CityConfig cityConfig, ClanAnnouncementConfig clanAnnouncementConfig, ClanBattleAuctionConfig clanBattleAuctionConfig, ReadOnlyEnum<ClanBattleCompetitorsTeamsSizeDescription> clanBattleCompetitorsTeamsSizes, ClanBattleConfig clanBattleConfig, ReadOnlyEnum<ClanBattleTierDescription> clanBattleTiers, ClanConfig clanConfig, ReadOnlyEnum<ClanConquestObjectTypeDescription> clanConquestObjectTypes, ReadOnlyEnum<ClanEmblemDescription> clanEmblemDescriptions, ReadOnlyEnum<ClanInviteSlotDescription> clanInviteSlotDescriptions, ReadOnlyEnum<ClanLanguageDescription> clanLanguageDescriptions, ReadOnlyEnum<ClanLogSlotDescription> clanLogSlotDescriptions, ReadOnlyEnum<ClanMemberSlotDescription> clanMemberSlotDescriptions, ReadOnlyEnum<ClanRankDescription> clanRankDescriptions, ClanLogsConfig clanLogsConfig, ClanNameConfig clanNameConfig, ReadOnlyEnum<UserClanRequestSlotDescription> userClanRequestSlotDescriptions, ClanSearchConfig clanSearchConfig, ClanTagConfig clanTagConfig, ClanTransactionCoinsConfig clanTransactionCoinsConfig, CloseSafeDoorConfig closeSafeDoorConfig, CoinsAccessConfig coinsAccessConfig, CollectionConfig collectionConfig, ReadOnlyEnum<CollectionDescription> collectionDescriptions, ReadOnlyEnum<CollectionTableDescription> collectionTables, ReadOnlyEnum<CollectionTableSlotDescription> collectionTableSlotDescriptions, ReadOnlyEnum<CollectionTableUpgradeSlotDescription> collectionTableUpgradeSlotDescriptions, ReadOnlyEnum<CompoundWallDescription> compoundWallDescriptions, ReadOnlyEnum<ContainerDrillDescription> containerDrillDescriptions, ReadOnlyEnum<ContainerDescription> containers, ReadOnlyEnum<ContainerTypeDescription> containerTypes, ContentConfig contentConfig, CopConfig copConfig, ReadOnlyEnum<CopCustomizeDescription> copCustomizeDescriptions, ReadOnlyEnum<CopPresetDescription> copPresets, ReadOnlyEnum<CryptoCoinsPackDescription> cryptoCoinsPacks, CryptoWorkbenchConfig cryptoWorkbenchConfig, ReadOnlyEnum<CryptoWorkbenchEfficiencyUpgradeDescription> cryptoWorkbenchEfficiencyUpgradeDescriptions, ReadOnlyEnum<CryptoWorkbenchDescription> cryptoWorkbenchDescriptions, ReadOnlyEnum<CryptoWorkbenchSpeedupUpgradeDescription> cryptoWorkbenchSpeedupUpgradeDescriptions, ReadOnlyEnum<CumulativeCargoDescription> cumulativeCargos, CumulativeChargerConfig cumulativeChargerConfig, ReadOnlyEnum<CumulativeChargerDescription> cumulativeChargers, ReadOnlyEnum<CumulativeItemDescription> cumulativeItems, ReadOnlyEnum<CumulativeItemTypeDescription> cumulativeItemTypes, CurrencyExchangeConfig currencyExchangeConfig, CustomizationConfig customizationConfig, ReadOnlyEnum<DamageZoneEffectDescription> damageZoneEffects, DebtConfig debtConfig, ReadOnlyEnum<DefenseBlockDefenseModuleDescription> defenseBlockDefenseModules, ReadOnlyEnum<DefenseBlockDescription> defenseBlocks, ReadOnlyEnum<DefenseBlockSpecialModuleDescription> defenseBlockSpecialModules, ReadOnlyEnum<DefenseBlockSpecialModuleTypeDescription> defenseBlockSpecialModuleTypes, DetentionPointsConfig detentionPointsConfig, DetentionPointsActionTypeConfig detentionPointsActionTypeConfig, ReadOnlyEnum<DetentionPointsActionTypeDescription> detentionPointsActionTypes, ReadOnlyEnum<DoorDescription> doors, ReadOnlyEnum<DirtyingLevelSettings> dirtyingLevelSettings, DrillConfig drillConfig, ReadOnlyEnum<EcuCarUpgradeDescription> ecuCarUpgrades, ReadOnlyEnum<EmotionBlendTreeDescription> emotionBlendTrees, ReadOnlyEnum<EmotionDescription> emotions, ReadOnlyEnum<EngineCoolingCarUpgradeDescription> engineCoolingCarUpgradeDescriptions, EvictConfig evictConfig, CharacterLaunderingConfig characterLaunderingConfig, FallDamageConfig fallDamageConfig, ReadOnlyEnum<FirstAidCabinetDescription> firstAidCabinetDescriptions, ReadOnlyEnum<FirstAidCabinetSlotDescription> firstAidCabinetSlots, FirstAidCabinetConfig firstAidCabinetConfig, ReadOnlyEnum<GrandHeistDescription> grandHeists, ReadOnlyEnum<GrenadeDescription> grenadeDescriptions, ReadOnlyEnum<HealItemDescription> healItemDescriptions, ReadOnlyEnum<HelicopterChassisDescription> helicopterChassisDescriptions, HelicopterConfig helicopterConfig, ReadOnlyEnum<HelicopterDescription> helicopterDescriptions, ReadOnlyEnum<HelicopterHandlingDescription> helicopterHandlingDescriptions, ReadOnlyEnum<HelicopterInteractionPointsDescription> helicopterInteractionPointsDescriptions, ReadOnlyEnum<HelicopterPhysicsDescription> helicopterPhysicsDescriptions, HelicopterReplicationConfig helicopterReplicationConfig, ReadOnlyEnum<HelicopterRotorsDescription> helicopterRotorsDescriptions, ReadOnlyEnum<HelicopterSlotDescription> helicopterSlotDescriptions, ReadOnlyEnum<HelicopterTrunkDescription> helicopterTrunkDescriptions, ReadOnlyEnum<HelicopterWheelsBaseDescription> helicopterWheelsBaseDescriptions, ReadOnlyEnum<HideObjectDescription> hideObjects, HoldingCellConfig holdingCellConfig, ReadOnlyEnum<HornCarUpgradeDescription> hornCarUpgradeDescriptions, ImprisonmentYearsConfig imprisonmentYearsConfig, ReadOnlyEnum<InventoryCellsSizeDescription> inventoryCellsSizes, InventoryItemCellsSize inventoryItemCellsSize, ReadOnlyEnum<InventoryItemDescription> inventoryItemDescriptions, ReadOnlyEnum<InventoryItemSellPriceModifier> inventoryItemSellPriceModifiers, ReadOnlyEnum<InventoryItemsPriceDescription> inventoryItemsPrices, InventorySizeConfig inventorySizeConfig, KnockdownStateConfig knockdownStateConfig, ReadOnlyEnum<LocationCharacterSlotsDescription> locationCharacterSlots, ReadOnlyEnum<LocationReplicationGridDescription> locationReplicationGrids, LootConfig lootConfig, LootNodeConfig lootNodeConfig, ReadOnlyEnum<LootNodeDescription> lootNodes, ReadOnlyEnum<LootNodeLootDescription> lootNodeLoots, LootNotificationConfig lootNotificationConfig, ReadOnlyEnum<LootObjectCollidersDescription> lootObjectColliders, ReadOnlyEnum<LootObjectItemDescription> lootObjectItems, LootTriggerConfig lootTriggerConfig, MailConfig mailConfig, ReadOnlyEnum<MailDescription> mailDescriptions, ReadOnlyEnum<MainBuildingDescription> mainBuildingDescriptions, ReadOnlyEnum<MainBuildingDoorSlotDescription> mainBuildingDoorSlots, ReadOnlyEnum<MainBuildingPlotWaterZoneSlotDescription> mainBuildingPlotWaterZoneSlots, ReadOnlyEnum<MainBuildingWindowBlindsSlotDescription> mainBuildingWindowBlindsSlots, MainMenuExitConfig mainMenuExitConfig, MeleeAttackConfig meleeAttackConfig, ReadOnlyEnum<MetalDetectorDescription> metalDetectors, MinimapConfig minimapConfig, MonetizationConfig monetizationConfig, MoneyWorkbenchBonusConfig moneyWorkbenchBonusConfig, ReadOnlyEnum<MoneyWorkbenchDescription> moneyWorkbenchDescriptions, ReadOnlyEnum<MoneyWorkbenchSpeedupUpgradeDescription> moneyWorkbenchSpeedupUpgradeDescriptions, ReadOnlyEnum<MoneyWorkbenchUpgradeDescription> moneyWorkbenchUpgradeDescriptions, NicknameConfig nicknameConfig, ReadOnlyEnum<NitroCarUpgradeDescription> nitroCarUpgradeDescriptions, NPCConfig npcConfig, ReadOnlyEnum<NPCDescription> npcs, ReadOnlyEnum<OutbuildingDescription> outbuildingDescriptions, OwnedSettlementConfig ownedSettlementConfig, PartyConfig partyConfig, PersonalDisconnectTimerConfig personalDisconnectTimerConfig, PersonalRepositoryConfig personalRepositoryConfig, ReadOnlyEnum<PhysicsCameraDescription> physicsCameras, ReadOnlyEnum<PhysicsCapsuleDescription> physicsCapsules, PhysicsMaterialConfig physicsMaterialConfig, ReadOnlyEnum<PhysicsMetalDetectorDescription> physicsMetalDetectors, ReadOnlyEnum<PlayerRoleDescription> playerRoleDescriptions, PlayerRolesConfig playerRolesConfig, ReadOnlyEnum<PlotBuildingCargoWorkbenchSlotDescription> plotBuildingCargoWorkbenchSlots, PlotBuildingConfig plotBuildingConfig, ReadOnlyEnum<PlotBuildingDecoderDescription> plotBuildingDecoderDescriptions, ReadOnlyEnum<PlotBuildingDefenseSettingsDescription> plotBuildingDefenseSettingDescriptions, ReadOnlyEnum<PlotCarSlotDescription> plotCarSlots, ReadOnlyEnum<PlotContainerDescription> plotContainerDescriptions, ReadOnlyEnum<PlotContainerContextDescription> plotContainerContextDescriptions, PlotLootConfig plotLootConfig, PlotSpotConfig plotSpotConfig, ReadOnlyEnum<PocketSlotDescription> pocketSlotDescriptions, ReadOnlyEnum<PointOfInterestDescription> pointOfInterestDescription, ReadOnlyEnum<PoliceBadgeDescription> policeBadges, PoliceBadgeRepositoryConfig policeBadgeRepositoryConfig, ReadOnlyEnum<PoliceCarTrunkDescription> policeCarTrunkDescriptions, ReadOnlyEnum<PoliceRadioCarUpgradeDescription> policeRadioCarUpgradeDescriptions, RandomStaticGeometryConfig randomStaticGeometryConfig, RealmConfig realmConfig, RealmNamesConfig realmNamesConfig, RealmTiersConfig realmTiersConfig, RealmVersionedDescriptionValues realmVersions, ReadOnlyEnum<RegionClusterDescription> regionClusters, ReadOnlyEnum<ReliableNotificationDescription> reliableNotifications, ReportConfig reportConfig, ReadOnlyEnum<ReportReasonDescription> reportReasons, ReadOnlyEnum<RestoreArmorDescription> restoreArmorDescriptions, ReadOnlyEnum<RobberAuthorityLevelDescription> robberAuthorityLevels, RobberAuthorityPointsConfig robberAuthorityPointsConfig, RouletteBetOddsConfig rouletteBetOddsConfig, ReadOnlyEnum<RouletteChipDescription> rouletteChipDescriptions, ReadOnlyEnum<RoulettePhaseDescription> roulettePhaseDescriptions, ReadOnlyEnum<RouletteBetDescription> rouletteBetDescriptions, RouletteConfig rouletteConfig, ReadOnlyEnum<BattlePassDescription> battlePassDescriptions, ReadOnlyEnum<BattlePassRandomItemDescription> battlePassRandomItems, SectorCenterConfig sectorCenterConfig, ReadOnlyEnum<SectorDescription> sectorDescriptions, SecurityAlarmConfig securityAlarmConfig, ReadOnlyEnum<SecurityPanelDescription> securityPanels, SerializationConfig serializationConfig, ReadOnlyEnum<SettlementBuildingDescription> settlementBuildingDescriptions, SettlementNameConfig settlementNameConfig, ReadOnlyEnum<ShelvingDescription> shelvingDescriptions, ReadOnlyEnum<ShelvingSlotDescription> shelvingSlots, ReadOnlyEnum<ShopPackDescription> shopPackDescriptions, SkeletonConfig skeletonConfig, SkeletonHitBoxConfig skeletonHitBoxConfig, ReadOnlyEnum<SteamCurrencyDescription> steamCurrencies, ReadOnlyEnum<SteamLanguageDescription> steamLanguages, ReadOnlyEnum<SteeringRackCarUpgradeDescription> steeringRackCarUpgradeDescriptions, StopRoomByPlayersCountConfig stopRoomByPlayersCountConfig, ReadOnlyEnum<StorageDescription> storageDescriptions, ReadOnlyEnum<StorageSlotDescription> storageSlots, SuicideConfig suicideConfig, SurrenderCommandConfig surrenderCommandConfig, SurrenderConfig surrenderConfig, ReadOnlyEnum<SuspensionCarUpgradeDescription> suspensionCarUpgradeDescriptions, TattooGradeConfig tattooGradeConfig, ReadOnlyEnum<TattooDescription> tattoos, ReadOnlyEnum<ThrowableItemDescription> throwableItemDescriptions, ReadOnlyEnum<ThrowableItemTypeDescription> throwableItemTypeDescriptions, ReadOnlyEnum<TierDescription> tierDescriptions, ReadOnlyEnum<TimeEffectDescription> timeEffectDescriptions, ReadOnlyEnum<TimeEffectTypeDescription> timeEffectTypeDescriptions, TraderConfig traderConfig, TraderInventoryConfig traderInventoryConfig, ReadOnlyEnum<TraderInventoryDescription> traderInventoryDescriptions, ReadOnlyEnum<TransactionDescription> transactions, ReadOnlyEnum<TransactionTierDescription> transactionTiers, ReadOnlyEnum<TrunkInventoryCarUpgradeDescription> trunkInventoryCarUpgradeDescriptions, ReadOnlyEnum<TrunkCargoInventoryCarUpgradeDescription> trunkCargoInventoryCarUpgradeDescriptions, ReadOnlyEnum<TurbochargerCarUpgradeDescription> turbochargerCarUpgradeDescriptions, UnlockSafeDoorConfig unlockSafeDoorConfig, ReadOnlyEnum<UsableItemDescription> usableItemDescriptions, ReadOnlyEnum<UsableItemTypeDescription> usableItemTypeDescriptions, ReadOnlyEnum<VehicleCollidersDescription> vehicleCollidersDescriptions, VehicleConfig vehicleConfig, ReadOnlyEnum<VehicleDrownPointsDescription> vehicleDrownPointsDescriptions, ReadOnlyEnum<VehicleEngineDescription> vehicleEngineDescriptions, ReadOnlyEnum<VehicleInteractDescription> vehicleInteractDescriptions, ReadOnlyEnum<VehicleSeatsDescription> vehicleSeatsDescriptions, VehicleSpawnConfig vehicleSpawnConfig, ReadOnlyEnum<VehicleSpawnPointDescription> vehicleSpawnPoints, ReadOnlyEnum<VehicleSuspensionDescription> vehicleSuspensionDescriptions, ReadOnlyEnum<VehicleTrunkInventorySettingsDescription> vehicleTrunkInventorySettingsDescriptions, VendorTreeConfig vendorTreeConfig, ReadOnlyEnum<VendorTreeNodeDescription> vendorTreeNodes, ReadOnlyEnum<VideoCardDescription> videoCardDescriptions, ReadOnlyEnum<VigilantNpcDescription> vigilantNpcs, VipConfig vipConfig, ReadOnlyEnum<VipTariffDescription> vipTariffDescriptions, WantedPointsConfig wantedPointsConfig, ReadOnlyEnum<WeaponAimCameraDescription> weaponAimCameraDescriptions, ReadOnlyEnum<WeaponAimModeDescription> weaponAimModeDescriptions, ReadOnlyEnum<WeaponBaseDescription> weaponBaseDescriptions, ReadOnlyEnum<WeaponCharacterSpeedDescription> weaponCharacterSpeedDescriptions, ReadOnlyEnum<WeaponDescription> weaponDescriptions, ReadOnlyEnum<WeaponReloadTypeDescription> weaponReloadTypeDescriptions, ReadOnlyEnum<WeaponShotPatternDescription> weaponShotPatternDescriptions, ReadOnlyEnum<WeaponSkinDescription> weaponSkinDescriptions, ReadOnlyEnum<WeaponSpreadDescription> weaponSpreadDescriptions)
		{
		}
	}
}
