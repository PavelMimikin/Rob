using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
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

namespace Models.References.Location
{
	public class LocationDescription : EnumItem
	{
		private static readonly Enum<LocationDescription> _enum;

		private readonly Func<LocationPlotSpotsDescription> _plotSpotsPresetsFunc;

		private readonly Func<BreakableCollidersResetConfig> _breakableCollidersResetConfigFunc;

		[CompilerGenerated]
		private readonly int _003CStartEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationEntersDescription _003CEnters_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CStaticGeometryFile_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CRandomStaticGeometryFile_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsSceneSettingsDescription _003CPhysicsSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationContainerDescription> _003CContainers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationDoorDescription> _003CDoors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<KinematicObjectsControllerEntityDescription> _003CKinematicObjectsControllers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationBorderExitDescription _003CExits_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<BreakableColliderSetDescription> _003CBreakableCollidersSets_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ValueTuple<Vector3, Quaternion>[] _003CBotWithVehiclesTransforms_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationVehicleSpawnDescription _003CCarSpawnPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationVehicleSpawnDescription _003CHelicopterSpawnPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationCopPointDescription _003CCopPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationSecurityAlarmDescription> _003CSecurityAlarms_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationPanelDescription> _003CSecurityPanels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationBuildingDescription> _003CBuildings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationSpatialDescription _003CSpatialProperties_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationMetalDetectorDescription> _003CMetalDetectors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationHideObjectDescription> _003CHideObjects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationNpcDescription> _003CNpcDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<TriggerDescription> _003CTriggerDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<WaterZoneEntityDescription> _003CWaterZones_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationSettlementCashDescription _003CSettlementCashDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsTest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CContainPlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyCollection<LocationCargoSellerDescription> _003CCargoSellerDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationBollardDescription> _003CBollards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<LocationClanBattleConquestObjectDescription> _003CClanBattleConquestObjects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationClanBattleConquestObjectDescription _003CSectorLocationClanBattleConquestObject_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationCargoExchangerDescription> _003CCargoExchangerDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationReplicationGridDescription _003CReplicationGridDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<LocationTattooUnlockDescription> _003CLocationTattooUnlockDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<LocationPrisonEscapeDescription> _003CLocationPrisonEscapeDescriptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<LocationBreakableColliderSetDescription> _003CLocationBreakableColliderSets_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DirtyingLevelSettings _003CDirtyingLevelSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsCustomizationAvailable_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsUnique_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasDynamicCulling_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasLocationEvents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationCashLootNodeDescription> _003CCashLootNodes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationPointOfInterestDescription> _003CPointsOfInterest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationPersonalRepositoryDescription _003CPersonalRepository_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationPoliceBadgeRepositoryDescription _003CPoliceBadgeRepository_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationEventCargoSpawnPointDescription> _003CLocationEventCargos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasPlayersPersonalTimer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasPlayersCountCheck_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasWaterZones_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasDamageZones_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasKillLogs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasTradersWeaponTierRestriction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<HoldingCellEntityDescription> _003CHoldingCells_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationBuyerDescription> _003CBuyers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationBarterTraderDescription> _003CBarterTraders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationCopRewardBoxDescription _003CCopRewardBox_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<LocationCharacterLaunderingDescription> _003CCharacterLaunderers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<LocationCashWithdrawalDescription> _003CCashWithdrawals_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<LocationBankManagerDescription> _003CBankManagers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationRouletteDescription> _003CRoulettes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationDefenseBlockDescription> _003CDefenseBlocks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<LocationDefenseBlockDescription, int[]> _003CDefenseBlocksConnectedEntityIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SettlementDatabaseEntitiesDescription _003CSettlementDatabaseEntities_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CLocationSellBonus_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CCargoExchangeRevenueBonus_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationLootNodeDescription> _003CLootNodes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<StaticLootObjectDescription> _003CStaticLootObjects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<RandomLootObjectDescription> _003CRandomLootObjects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationLootableObjectGroupDescription> _003CLootableObjectGroups_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<DamageZoneDescription> _003CDamageZones_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LootableObjectGroupResetSettingsDescription _003CLootableObjectGroupResetSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CRentSignIdBySpotIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationReplicationGroupDescription> _003CReplicationGroups_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OrientedPoint[] _003CCopRecruitingSpawnPoints_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LocationDescription _003CSettlement_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LocationDescription _003CSectorCenter_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LocationDescription _003CSettlement2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LocationDescription _003CHub_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LocationDescription _003CCity_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LocationDescription _003CPrison_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LocationDescription _003CTest_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LocationDescription _003CBlocking_003Ek__BackingField;

		public static ReadOnlyEnum<LocationDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public int StartEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CStartEntityId_003Ek__BackingField;
			}
		}

		public LocationEntersDescription Enters
		{
			[CompilerGenerated]
			get
			{
				return _003CEnters_003Ek__BackingField;
			}
		}

		public string StaticGeometryFile
		{
			[CompilerGenerated]
			get
			{
				return _003CStaticGeometryFile_003Ek__BackingField;
			}
		}

		public string RandomStaticGeometryFile
		{
			[CompilerGenerated]
			get
			{
				return _003CRandomStaticGeometryFile_003Ek__BackingField;
			}
		}

		public PhysicsSceneSettingsDescription PhysicsSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsSettings_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationContainerDescription> Containers
		{
			[CompilerGenerated]
			get
			{
				return _003CContainers_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationDoorDescription> Doors
		{
			[CompilerGenerated]
			get
			{
				return _003CDoors_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<KinematicObjectsControllerEntityDescription> KinematicObjectsControllers
		{
			[CompilerGenerated]
			get
			{
				return _003CKinematicObjectsControllers_003Ek__BackingField;
			}
		}

		public LocationBorderExitDescription Exits
		{
			[CompilerGenerated]
			get
			{
				return _003CExits_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<BreakableColliderSetDescription> BreakableCollidersSets
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakableCollidersSets_003Ek__BackingField;
			}
		}

		public ValueTuple<Vector3, Quaternion>[] BotWithVehiclesTransforms
		{
			[CompilerGenerated]
			get
			{
				return _003CBotWithVehiclesTransforms_003Ek__BackingField;
			}
		}

		public LocationVehicleSpawnDescription CarSpawnPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CCarSpawnPoints_003Ek__BackingField;
			}
		}

		public LocationVehicleSpawnDescription HelicopterSpawnPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterSpawnPoints_003Ek__BackingField;
			}
		}

		public LocationCopPointDescription CopPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CCopPoint_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationSecurityAlarmDescription> SecurityAlarms
		{
			[CompilerGenerated]
			get
			{
				return _003CSecurityAlarms_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationPanelDescription> SecurityPanels
		{
			[CompilerGenerated]
			get
			{
				return _003CSecurityPanels_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationBuildingDescription> Buildings
		{
			[CompilerGenerated]
			get
			{
				return _003CBuildings_003Ek__BackingField;
			}
		}

		public LocationSpatialDescription SpatialProperties
		{
			[CompilerGenerated]
			get
			{
				return _003CSpatialProperties_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationMetalDetectorDescription> MetalDetectors
		{
			[CompilerGenerated]
			get
			{
				return _003CMetalDetectors_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationHideObjectDescription> HideObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CHideObjects_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationNpcDescription> NpcDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CNpcDescriptions_003Ek__BackingField;
			}
		}

		public IReadOnlyList<TriggerDescription> TriggerDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CTriggerDescriptions_003Ek__BackingField;
			}
		}

		public IReadOnlyList<WaterZoneEntityDescription> WaterZones
		{
			[CompilerGenerated]
			get
			{
				return _003CWaterZones_003Ek__BackingField;
			}
		}

		public LocationSettlementCashDescription SettlementCashDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementCashDescription_003Ek__BackingField;
			}
		}

		public bool IsTest
		{
			[CompilerGenerated]
			get
			{
				return _003CIsTest_003Ek__BackingField;
			}
		}

		public bool ContainPlots
		{
			[CompilerGenerated]
			get
			{
				return _003CContainPlots_003Ek__BackingField;
			}
		}

		public IReadOnlyCollection<LocationCargoSellerDescription> CargoSellerDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoSellerDescriptions_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationBollardDescription> Bollards
		{
			[CompilerGenerated]
			get
			{
				return _003CBollards_003Ek__BackingField;
			}
		}

		public LocationPlotSpotsDescription PlotSpotsPresets
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyList<LocationClanBattleConquestObjectDescription> ClanBattleConquestObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleConquestObjects_003Ek__BackingField;
			}
		}

		public LocationClanBattleConquestObjectDescription SectorLocationClanBattleConquestObject
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorLocationClanBattleConquestObject_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationCargoExchangerDescription> CargoExchangerDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangerDescriptions_003Ek__BackingField;
			}
		}

		public LocationReplicationGridDescription ReplicationGridDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CReplicationGridDescription_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationTattooUnlockDescription> LocationTattooUnlockDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationTattooUnlockDescriptions_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationPrisonEscapeDescription> LocationPrisonEscapeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationPrisonEscapeDescriptions_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationBreakableColliderSetDescription> LocationBreakableColliderSets
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationBreakableColliderSets_003Ek__BackingField;
			}
		}

		public BreakableCollidersResetConfig BreakableCollidersResetConfig
		{
			get
			{
				return null;
			}
		}

		public DirtyingLevelSettings DirtyingLevelSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CDirtyingLevelSettings_003Ek__BackingField;
			}
		}

		public bool IsCustomizationAvailable
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCustomizationAvailable_003Ek__BackingField;
			}
		}

		public bool IsUnique
		{
			[CompilerGenerated]
			get
			{
				return _003CIsUnique_003Ek__BackingField;
			}
		}

		public bool HasDynamicCulling
		{
			[CompilerGenerated]
			get
			{
				return _003CHasDynamicCulling_003Ek__BackingField;
			}
		}

		public bool HasLocationEvents
		{
			[CompilerGenerated]
			get
			{
				return _003CHasLocationEvents_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationCashLootNodeDescription> CashLootNodes
		{
			[CompilerGenerated]
			get
			{
				return _003CCashLootNodes_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationPointOfInterestDescription> PointsOfInterest
		{
			[CompilerGenerated]
			get
			{
				return _003CPointsOfInterest_003Ek__BackingField;
			}
		}

		public LocationPersonalRepositoryDescription PersonalRepository
		{
			[CompilerGenerated]
			get
			{
				return _003CPersonalRepository_003Ek__BackingField;
			}
		}

		public LocationPoliceBadgeRepositoryDescription PoliceBadgeRepository
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceBadgeRepository_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationEventCargoSpawnPointDescription> LocationEventCargos
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationEventCargos_003Ek__BackingField;
			}
		}

		public bool HasPlayersPersonalTimer
		{
			[CompilerGenerated]
			get
			{
				return _003CHasPlayersPersonalTimer_003Ek__BackingField;
			}
		}

		public bool HasPlayersCountCheck
		{
			[CompilerGenerated]
			get
			{
				return _003CHasPlayersCountCheck_003Ek__BackingField;
			}
		}

		public bool HasWaterZones
		{
			[CompilerGenerated]
			get
			{
				return _003CHasWaterZones_003Ek__BackingField;
			}
		}

		public bool HasDamageZones
		{
			[CompilerGenerated]
			get
			{
				return _003CHasDamageZones_003Ek__BackingField;
			}
		}

		public bool HasKillLogs
		{
			[CompilerGenerated]
			get
			{
				return _003CHasKillLogs_003Ek__BackingField;
			}
		}

		public bool HasTradersWeaponTierRestriction
		{
			[CompilerGenerated]
			get
			{
				return _003CHasTradersWeaponTierRestriction_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<HoldingCellEntityDescription> HoldingCells
		{
			[CompilerGenerated]
			get
			{
				return _003CHoldingCells_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationBuyerDescription> Buyers
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyers_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationBarterTraderDescription> BarterTraders
		{
			[CompilerGenerated]
			get
			{
				return _003CBarterTraders_003Ek__BackingField;
			}
		}

		public LocationCopRewardBoxDescription CopRewardBox
		{
			[CompilerGenerated]
			get
			{
				return _003CCopRewardBox_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationCharacterLaunderingDescription> CharacterLaunderers
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterLaunderers_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationCashWithdrawalDescription> CashWithdrawals
		{
			[CompilerGenerated]
			get
			{
				return _003CCashWithdrawals_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationBankManagerDescription> BankManagers
		{
			[CompilerGenerated]
			get
			{
				return _003CBankManagers_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationRouletteDescription> Roulettes
		{
			[CompilerGenerated]
			get
			{
				return _003CRoulettes_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationDefenseBlockDescription> DefenseBlocks
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlocks_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<LocationDefenseBlockDescription, int[]> DefenseBlocksConnectedEntityIds
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlocksConnectedEntityIds_003Ek__BackingField;
			}
		}

		public SettlementDatabaseEntitiesDescription SettlementDatabaseEntities
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementDatabaseEntities_003Ek__BackingField;
			}
		}

		public float LocationSellBonus
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationSellBonus_003Ek__BackingField;
			}
		}

		public float CargoExchangeRevenueBonus
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeRevenueBonus_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationLootNodeDescription> LootNodes
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNodes_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<StaticLootObjectDescription> StaticLootObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CStaticLootObjects_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<RandomLootObjectDescription> RandomLootObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CRandomLootObjects_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationLootableObjectGroupDescription> LootableObjectGroups
		{
			[CompilerGenerated]
			get
			{
				return _003CLootableObjectGroups_003Ek__BackingField;
			}
		}

		public IReadOnlyList<DamageZoneDescription> DamageZones
		{
			[CompilerGenerated]
			get
			{
				return _003CDamageZones_003Ek__BackingField;
			}
		}

		public LootableObjectGroupResetSettingsDescription LootableObjectGroupResetSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CLootableObjectGroupResetSettings_003Ek__BackingField;
			}
		}

		public IReadOnlyList<int> RentSignIdBySpotIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CRentSignIdBySpotIndex_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<LocationReplicationGroupDescription> ReplicationGroups
		{
			[CompilerGenerated]
			get
			{
				return _003CReplicationGroups_003Ek__BackingField;
			}
		}

		public OrientedPoint[] CopRecruitingSpawnPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CCopRecruitingSpawnPoints_003Ek__BackingField;
			}
		}

		public bool HasSettlementCash
		{
			get
			{
				return false;
			}
		}

		public bool HasCharacterLaundererCash
		{
			get
			{
				return false;
			}
		}

		public bool HasHoldingCells
		{
			get
			{
				return false;
			}
		}

		public bool HasBuyers
		{
			get
			{
				return false;
			}
		}

		public bool HasCargoExchanger
		{
			get
			{
				return false;
			}
		}

		public bool HasMoneyLaundering
		{
			get
			{
				return false;
			}
		}

		public bool HasRoulette
		{
			get
			{
				return false;
			}
		}

		public static LocationDescription Settlement
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlement_003Ek__BackingField;
			}
		}

		public static LocationDescription SectorCenter
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorCenter_003Ek__BackingField;
			}
		}

		public static LocationDescription Settlement2
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlement2_003Ek__BackingField;
			}
		}

		public static LocationDescription Hub
		{
			[CompilerGenerated]
			get
			{
				return _003CHub_003Ek__BackingField;
			}
		}

		public static LocationDescription City
		{
			[CompilerGenerated]
			get
			{
				return _003CCity_003Ek__BackingField;
			}
		}

		public static LocationDescription Prison
		{
			[CompilerGenerated]
			get
			{
				return _003CPrison_003Ek__BackingField;
			}
		}

		public static LocationDescription Test
		{
			[CompilerGenerated]
			get
			{
				return _003CTest_003Ek__BackingField;
			}
		}

		public static LocationDescription Blocking
		{
			[CompilerGenerated]
			get
			{
				return _003CBlocking_003Ek__BackingField;
			}
		}

		private LocationDescription(string id, LocationEntersDescription enters, string staticGeometryFile, string randomStaticGeometryFile, LocationBorderExitDescription exits, PhysicsSceneSettingsDescription physicsSettings, ValueTuple<Vector3, Quaternion>[] botWithVehiclesTransforms, LocationVehicleSpawnDescription carSpawnPoints, LocationCopPointDescription copPoint, ILocationContextBuilder contextBuilder, LocationSpatialDescription spatialProperties, bool isTest, LocationVehicleSpawnDescription helicopterSpawnPoints, bool containPlots, Func<LocationPlotSpotsDescription> plotSpotsPresetsFunc, LocationReplicationGridDescription replicationGridDescription, Func<BreakableCollidersResetConfig> breakableCollidersResetConfigFunc, DirtyingLevelSettings dirtyingLevelSettings, bool isCustomizationAvailable, bool isUnique, bool hasDynamicCulling, bool hasLocationEvents, bool hasPlayersPersonalTimer, bool hasPlayersCountCheck, bool hasWaterZones, bool hasDamageZones, bool hasKillLogs, float locationSellBonus, float cargoExchangeRevenueBonus, LootableObjectGroupResetSettingsDescription lootableObjectGroupResetSettings, bool hasTradersWeaponTierRestrictionRestriction)
			: base(null, 0)
		{
		}
	}
}
