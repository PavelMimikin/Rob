using System;
using System.Collections.Generic;
using System.Numerics;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.References.BankManager;
using Models.References.Barter;
using Models.References.Bollard;
using Models.References.BreakableCollider;
using Models.References.Building;
using Models.References.Buyer;
using Models.References.Cargo;
using Models.References.CargoSeller;
using Models.References.CashLootNode;
using Models.References.CashWithdrawal;
using Models.References.CharacterLaundering;
using Models.References.ClanBattle;
using Models.References.Container;
using Models.References.Cop;
using Models.References.DamageZone;
using Models.References.DefenseBlock;
using Models.References.DirtyingSettings;
using Models.References.Door;
using Models.References.HideObject;
using Models.References.HoldingCell;
using Models.References.KinematicObject;
using Models.References.Location.LocationContext;
using Models.References.Location.LocationPlotSpotsPresets;
using Models.References.Location.LocationTraders;
using Models.References.Location.LocationVehiclesSpawnPoints;
using Models.References.LocationReplicationGroup;
using Models.References.LootNode;
using Models.References.LootObject;
using Models.References.LootableObjectGroup;
using Models.References.MetalDetector;
using Models.References.PersonalRepository;
using Models.References.Physics;
using Models.References.PointOfInterest;
using Models.References.PoliceBadgeRepository;
using Models.References.Prison;
using Models.References.Roulette;
using Models.References.SecurityAlarm;
using Models.References.SecurityPanel;
using Models.References.SettlementDatabaseEntity;
using Models.References.Tattoo;
using Models.References.Trigger;
using Models.References.Water;

namespace Models.References.Location;

public class LocationDescription : EnumItem
{
	private static readonly Enum<LocationDescription> _enum;

	private readonly Func<LocationPlotSpotsDescription> _plotSpotsPresetsFunc;

	private readonly Func<BreakableCollidersResetConfig> _breakableCollidersResetConfigFunc;

	public static ReadOnlyEnum<LocationDescription> Enum => null;

	public int StartEntityId { get; }

	public LocationEntersDescription Enters { get; }

	public string StaticGeometryFile { get; }

	public string RandomStaticGeometryFile { get; }

	public PhysicsSceneSettingsDescription PhysicsSettings { get; }

	public ReadOnlyEnum<LocationContainerDescription> Containers { get; }

	public ReadOnlyEnum<LocationDoorDescription> Doors { get; }

	public ReadOnlyEnum<KinematicObjectsControllerEntityDescription> KinematicObjectsControllers { get; }

	public LocationBorderExitDescription Exits { get; }

	public ReadOnlyEnum<BreakableColliderSetDescription> BreakableCollidersSets { get; }

	public (Vector3, Quaternion)[] BotWithVehiclesTransforms { get; }

	public LocationVehicleSpawnDescription CarSpawnPoints { get; }

	public LocationVehicleSpawnDescription HelicopterSpawnPoints { get; }

	public LocationCopPointDescription CopPoint { get; }

	public ReadOnlyEnum<LocationSecurityAlarmDescription> SecurityAlarms { get; }

	public ReadOnlyEnum<LocationPanelDescription> SecurityPanels { get; }

	public ReadOnlyEnum<LocationBuildingDescription> Buildings { get; }

	public LocationSpatialDescription SpatialProperties { get; }

	public ReadOnlyEnum<LocationMetalDetectorDescription> MetalDetectors { get; }

	public ReadOnlyEnum<LocationHideObjectDescription> HideObjects { get; }

	public ReadOnlyEnum<LocationNpcDescription> NpcDescriptions { get; }

	public IReadOnlyList<TriggerDescription> TriggerDescriptions { get; }

	public IReadOnlyList<WaterZoneEntityDescription> WaterZones { get; }

	public LocationSettlementCashDescription SettlementCashDescription { get; }

	public bool IsTest { get; }

	public bool ContainPlots { get; }

	public IReadOnlyCollection<LocationCargoSellerDescription> CargoSellerDescriptions { get; }

	public ReadOnlyEnum<LocationBollardDescription> Bollards { get; }

	public LocationPlotSpotsDescription PlotSpotsPresets => null;

	public IReadOnlyList<LocationClanBattleConquestObjectDescription> ClanBattleConquestObjects { get; }

	public LocationClanBattleConquestObjectDescription SectorLocationClanBattleConquestObject { get; }

	public ReadOnlyEnum<LocationCargoExchangerDescription> CargoExchangerDescriptions { get; }

	public LocationReplicationGridDescription ReplicationGridDescription { get; }

	public IReadOnlyList<LocationTattooUnlockDescription> LocationTattooUnlockDescriptions { get; }

	public IReadOnlyList<LocationPrisonEscapeDescription> LocationPrisonEscapeDescriptions { get; }

	public IReadOnlyList<LocationBreakableColliderSetDescription> LocationBreakableColliderSets { get; }

	public BreakableCollidersResetConfig BreakableCollidersResetConfig => null;

	public DirtyingLevelSettings DirtyingLevelSettings { get; }

	public bool IsCustomizationAvailable { get; }

	public bool IsUnique { get; }

	public bool HasDynamicCulling { get; }

	public bool HasLocationEvents { get; }

	public ReadOnlyEnum<LocationCashLootNodeDescription> CashLootNodes { get; }

	public ReadOnlyEnum<LocationPointOfInterestDescription> PointsOfInterest { get; }

	public LocationPersonalRepositoryDescription PersonalRepository { get; }

	public LocationPoliceBadgeRepositoryDescription PoliceBadgeRepository { get; }

	public ReadOnlyEnum<LocationEventCargoSpawnPointDescription> LocationEventCargos { get; }

	public bool HasPlayersPersonalTimer { get; }

	public bool HasPlayersCountCheck { get; }

	public bool HasWaterZones { get; }

	public bool HasDamageZones { get; }

	public bool HasKillLogs { get; }

	public bool HasTradersWeaponTierRestriction { get; }

	public ReadOnlyEnum<HoldingCellEntityDescription> HoldingCells { get; }

	public ReadOnlyEnum<LocationBuyerDescription> Buyers { get; }

	public ReadOnlyEnum<LocationBarterTraderDescription> BarterTraders { get; }

	public LocationCopRewardBoxDescription CopRewardBox { get; }

	public IReadOnlyList<LocationCharacterLaunderingDescription> CharacterLaunderers { get; }

	public IReadOnlyList<LocationCashWithdrawalDescription> CashWithdrawals { get; }

	public IReadOnlyList<LocationBankManagerDescription> BankManagers { get; }

	public ReadOnlyEnum<LocationRouletteDescription> Roulettes { get; }

	public ReadOnlyEnum<LocationDefenseBlockDescription> DefenseBlocks { get; }

	public IReadOnlyDictionary<LocationDefenseBlockDescription, int[]> DefenseBlocksConnectedEntityIds { get; }

	public SettlementDatabaseEntitiesDescription SettlementDatabaseEntities { get; }

	public float LocationSellBonus { get; }

	public float CargoExchangeRevenueBonus { get; }

	public ReadOnlyEnum<LocationLootNodeDescription> LootNodes { get; }

	public ReadOnlyEnum<StaticLootObjectDescription> StaticLootObjects { get; }

	public ReadOnlyEnum<RandomLootObjectDescription> RandomLootObjects { get; }

	public ReadOnlyEnum<LocationLootableObjectGroupDescription> LootableObjectGroups { get; }

	public IReadOnlyList<DamageZoneDescription> DamageZones { get; }

	public LootableObjectGroupResetSettingsDescription LootableObjectGroupResetSettings { get; }

	public IReadOnlyList<int> RentSignIdBySpotIndex { get; }

	public ReadOnlyEnum<LocationReplicationGroupDescription> ReplicationGroups { get; }

	public OrientedPoint[] CopRecruitingSpawnPoints { get; }

	public bool HasSettlementCash => false;

	public bool HasCharacterLaundererCash => false;

	public bool HasHoldingCells => false;

	public bool HasBuyers => false;

	public bool HasCargoExchanger => false;

	public bool HasMoneyLaundering => false;

	public bool HasRoulette => false;

	public static LocationDescription Settlement { get; }

	public static LocationDescription SectorCenter { get; }

	public static LocationDescription Settlement2 { get; }

	public static LocationDescription Hub { get; }

	public static LocationDescription City { get; }

	public static LocationDescription Prison { get; }

	public static LocationDescription Test { get; }

	public static LocationDescription Blocking { get; }

	private LocationDescription(string id, LocationEntersDescription enters, string staticGeometryFile, string randomStaticGeometryFile, LocationBorderExitDescription exits, PhysicsSceneSettingsDescription physicsSettings, (Vector3, Quaternion)[] botWithVehiclesTransforms, LocationVehicleSpawnDescription carSpawnPoints, LocationCopPointDescription copPoint, ILocationContextBuilder contextBuilder, LocationSpatialDescription spatialProperties, bool isTest, LocationVehicleSpawnDescription helicopterSpawnPoints, bool containPlots, Func<LocationPlotSpotsDescription> plotSpotsPresetsFunc, LocationReplicationGridDescription replicationGridDescription, Func<BreakableCollidersResetConfig> breakableCollidersResetConfigFunc, DirtyingLevelSettings dirtyingLevelSettings, bool isCustomizationAvailable, bool isUnique, bool hasDynamicCulling, bool hasLocationEvents, bool hasPlayersPersonalTimer, bool hasPlayersCountCheck, bool hasWaterZones, bool hasDamageZones, bool hasKillLogs, float locationSellBonus, float cargoExchangeRevenueBonus, LootableObjectGroupResetSettingsDescription lootableObjectGroupResetSettings, bool hasTradersWeaponTierRestrictionRestriction)
		: base(null, 0)
	{
	}
}
