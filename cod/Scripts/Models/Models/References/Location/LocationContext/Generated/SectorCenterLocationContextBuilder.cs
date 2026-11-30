using System;
using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.Access;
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
using Models.References.CumulativeObjects;
using Models.References.DamageZone;
using Models.References.DefenseBlock;
using Models.References.Door;
using Models.References.HideObject;
using Models.References.HoldingCell;
using Models.References.KinematicObject;
using Models.References.Location.LocationTraders;
using Models.References.LocationReplicationGroup;
using Models.References.LootNode;
using Models.References.LootObject;
using Models.References.LootableObjectGroup;
using Models.References.MetalDetector;
using Models.References.PersonalRepository;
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

namespace Models.References.Location.LocationContext.Generated
{
	public class SectorCenterLocationContextBuilder : ILocationContextBuilder
	{
		public ValueTuple<int, ReadOnlyEnum<LocationContainerDescription>, ReadOnlyEnum<LocationDoorDescription>, ReadOnlyEnum<KinematicObjectsControllerEntityDescription>, ReadOnlyEnum<BreakableColliderSetDescription>, ReadOnlyEnum<LocationSecurityAlarmDescription>, ReadOnlyEnum<LocationPanelDescription>, ValueTuple<ReadOnlyEnum<LocationBuildingDescription>, ReadOnlyEnum<LocationMetalDetectorDescription>, ReadOnlyEnum<LocationHideObjectDescription>, ReadOnlyEnum<LocationNpcDescription>, IReadOnlyList<TriggerDescription>, IReadOnlyCollection<LocationCargoSellerDescription>, ReadOnlyEnum<LocationBollardDescription>, ValueTuple<IReadOnlyList<LocationClanBattleConquestObjectDescription>, LocationClanBattleConquestObjectDescription, ReadOnlyEnum<LocationCargoExchangerDescription>, LocationSettlementCashDescription, IReadOnlyList<LocationTattooUnlockDescription>, IReadOnlyList<LocationPrisonEscapeDescription>, IReadOnlyList<LocationBreakableColliderSetDescription>, ValueTuple<ReadOnlyEnum<LocationCashLootNodeDescription>, ReadOnlyEnum<LocationEventCargoSpawnPointDescription>, IReadOnlyList<WaterZoneEntityDescription>, ReadOnlyEnum<HoldingCellEntityDescription>, ReadOnlyEnum<LocationBuyerDescription>, ReadOnlyEnum<LocationBarterTraderDescription>, LocationCopRewardBoxDescription, ValueTuple<IReadOnlyList<LocationCharacterLaunderingDescription>, IReadOnlyList<LocationCashWithdrawalDescription>, IReadOnlyList<LocationBankManagerDescription>, ReadOnlyEnum<LocationRouletteDescription>, ReadOnlyEnum<LocationDefenseBlockDescription>, IReadOnlyDictionary<LocationDefenseBlockDescription, int[]>, SettlementDatabaseEntitiesDescription, ValueTuple<ReadOnlyEnum<LocationPointOfInterestDescription>, LocationPersonalRepositoryDescription, LocationPoliceBadgeRepositoryDescription, ReadOnlyEnum<LocationLootNodeDescription>, ReadOnlyEnum<StaticLootObjectDescription>, ReadOnlyEnum<RandomLootObjectDescription>, ReadOnlyEnum<LocationLootableObjectGroupDescription>, ValueTuple<IReadOnlyList<DamageZoneDescription>, IReadOnlyList<int>, ReadOnlyEnum<LocationReplicationGroupDescription>, OrientedPoint[]>>>>>>> Build()
		{
			return default(ValueTuple<int, ReadOnlyEnum<LocationContainerDescription>, ReadOnlyEnum<LocationDoorDescription>, ReadOnlyEnum<KinematicObjectsControllerEntityDescription>, ReadOnlyEnum<BreakableColliderSetDescription>, ReadOnlyEnum<LocationSecurityAlarmDescription>, ReadOnlyEnum<LocationPanelDescription>, ValueTuple<ReadOnlyEnum<LocationBuildingDescription>, ReadOnlyEnum<LocationMetalDetectorDescription>, ReadOnlyEnum<LocationHideObjectDescription>, ReadOnlyEnum<LocationNpcDescription>, IReadOnlyList<TriggerDescription>, IReadOnlyCollection<LocationCargoSellerDescription>, ReadOnlyEnum<LocationBollardDescription>, ValueTuple<IReadOnlyList<LocationClanBattleConquestObjectDescription>, LocationClanBattleConquestObjectDescription, ReadOnlyEnum<LocationCargoExchangerDescription>, LocationSettlementCashDescription, IReadOnlyList<LocationTattooUnlockDescription>, IReadOnlyList<LocationPrisonEscapeDescription>, IReadOnlyList<LocationBreakableColliderSetDescription>, ValueTuple<ReadOnlyEnum<LocationCashLootNodeDescription>, ReadOnlyEnum<LocationEventCargoSpawnPointDescription>, IReadOnlyList<WaterZoneEntityDescription>, ReadOnlyEnum<HoldingCellEntityDescription>, ReadOnlyEnum<LocationBuyerDescription>, ReadOnlyEnum<LocationBarterTraderDescription>, LocationCopRewardBoxDescription, ValueTuple<IReadOnlyList<LocationCharacterLaunderingDescription>, IReadOnlyList<LocationCashWithdrawalDescription>, IReadOnlyList<LocationBankManagerDescription>, ReadOnlyEnum<LocationRouletteDescription>, ReadOnlyEnum<LocationDefenseBlockDescription>, IReadOnlyDictionary<LocationDefenseBlockDescription, int[]>, SettlementDatabaseEntitiesDescription, ValueTuple<ReadOnlyEnum<LocationPointOfInterestDescription>, LocationPersonalRepositoryDescription, LocationPoliceBadgeRepositoryDescription, ReadOnlyEnum<LocationLootNodeDescription>, ReadOnlyEnum<StaticLootObjectDescription>, ReadOnlyEnum<RandomLootObjectDescription>, ReadOnlyEnum<LocationLootableObjectGroupDescription>, ValueTuple<IReadOnlyList<DamageZoneDescription>, IReadOnlyList<int>, ReadOnlyEnum<LocationReplicationGroupDescription>, OrientedPoint[]>>>>>>>);
		}

		private IReadOnlyList<LocationAccessEntityDescription> BuildAccessEntities()
		{
			return null;
		}

		private ReadOnlyEnum<LocationSecurityAlarmDescription> BuildAlarms()
		{
			return null;
		}

		private ReadOnlyEnum<LocationPanelDescription> BuildSecurityPanels(ReadOnlyEnum<LocationSecurityAlarmDescription> alarms)
		{
			return null;
		}

		private ReadOnlyEnum<LocationContainerDescription> BuildContainers(ReadOnlyEnum<LocationSecurityAlarmDescription> alarms)
		{
			return null;
		}

		private ReadOnlyEnum<LocationDoorDescription> BuildDoors(ReadOnlyEnum<LocationSecurityAlarmDescription> alarms)
		{
			return null;
		}

		private IReadOnlyList<StaticLootObjectDescription> BuildLootObjects(ReadOnlyEnum<LocationSecurityAlarmDescription> alarms)
		{
			return null;
		}

		private ReadOnlyEnum<BreakableColliderSetDescription> BuildBreakableColliders(ReadOnlyEnum<LocationSecurityAlarmDescription> alarms)
		{
			return null;
		}

		private ReadOnlyEnum<LocationHideObjectDescription> BuildHideObjects()
		{
			return null;
		}

		private ValueTuple<ReadOnlyEnum<LocationNpcDescription>, IReadOnlyList<LocationNpcDescription>> BuildNpcs()
		{
			return default(ValueTuple<ReadOnlyEnum<LocationNpcDescription>, IReadOnlyList<LocationNpcDescription>>);
		}

		private IReadOnlyList<LocationLootNodeDescription> BuildLootNodes(ReadOnlyEnum<LocationSecurityAlarmDescription> alarms)
		{
			return null;
		}

		private IReadOnlyList<LocationCumulativeChargerDescription> BuildCumulativeChargers()
		{
			return null;
		}

		private IReadOnlyList<LocationBuildingGroupLootDescription> BuildGroupLoots(ReadOnlyEnum<LocationContainerDescription> containers, IReadOnlyList<LocationLootNodeDescription> buildingLootNodes)
		{
			return null;
		}

		private IReadOnlyList<LocationStaticCargoDescription> BuildStaticCargos()
		{
			return null;
		}

		private IReadOnlyList<LocationRandomCargoDescription> BuildRandomCargos()
		{
			return null;
		}

		private ReadOnlyEnum<KinematicObjectsControllerEntityDescription> BuildKinematicObjectsControllers()
		{
			return null;
		}

		private ReadOnlyEnum<LocationBuildingDescription> BuildBuildings(ReadOnlyEnum<LocationSecurityAlarmDescription> alarms, ReadOnlyEnum<LocationPanelDescription> securityPanels, ReadOnlyEnum<LocationContainerDescription> containers, ReadOnlyEnum<LocationDoorDescription> doors, ReadOnlyEnum<KinematicObjectsControllerEntityDescription> kinematicObjectsControllers, ReadOnlyEnum<BreakableColliderSetDescription> breakableCollidersSets, IReadOnlyList<StaticLootObjectDescription> lootObjects, ReadOnlyEnum<LocationHideObjectDescription> hideObjects, IReadOnlyList<LocationNpcDescription> locationNpcs, IReadOnlyList<LocationLootNodeDescription> buildingLootNodes, IReadOnlyList<LocationCumulativeChargerDescription> cumulativeChargers, IReadOnlyList<LocationBuildingGroupLootDescription> groupLoots, IReadOnlyList<LocationStaticCargoDescription> staticCargos, IReadOnlyList<LocationRandomCargoDescription> randomCargos, IReadOnlyList<LocationAccessEntityDescription> accessEntities)
		{
			return null;
		}

		private IReadOnlyList<TriggerDescription> BuildTriggers()
		{
			return null;
		}

		private IReadOnlyList<WaterZoneEntityDescription> BuildWaterZones()
		{
			return null;
		}

		private IReadOnlyList<LocationClanBattleConquestObjectDescription> BuildClanBattleConquestObjects()
		{
			return null;
		}

		private ReadOnlyEnum<LocationPointOfInterestDescription> BuildPointsOfInterest()
		{
			return null;
		}

		private ReadOnlyEnum<LocationReplicationGroupDescription> BuildReplicationGroups()
		{
			return null;
		}
	}
}
