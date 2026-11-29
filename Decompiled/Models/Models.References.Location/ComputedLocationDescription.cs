using System.Collections.Generic;
using Framework.Core.Collections;
using Framework.Replication.Enum;
using Models.References.Access;
using Models.References.BankManager;
using Models.References.Bollard;
using Models.References.BreakableCollider;
using Models.References.Building;
using Models.References.Buyer;
using Models.References.Cargo;
using Models.References.CargoSeller;
using Models.References.CashLootNode;
using Models.References.ClanBattle;
using Models.References.Container;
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
using Models.References.PointOfInterest;
using Models.References.Roulette;
using Models.References.Tattoo;
using Models.References.VigilantNpc;

namespace Models.References.Location;

public class ComputedLocationDescription
{
	public ReadOnly.Dictionary<int, LocationAccessEntityDescription> AccessEntities { get; }

	public ReadOnly.Dictionary<int, LocationAccessEntityDescription> AccessEntitiesByLockedEntityIds { get; }

	public ReadOnly.Dictionary<LocationAccessEntityDescription, int> LockedEntityIdsByAccessEntities { get; }

	public ReadOnly.Dictionary<int, LocationBuildingDescription> BuildingsByEntityIds { get; }

	public ReadOnly.Dictionary<int, LocationBuildingDescription> BuildingsByBuildingEntityId { get; }

	public ReadOnly.Dictionary<int, LocationLootableObjectGroupDescription> LootableObjectGroupsByEntityIds { get; }

	public ReadOnly.Dictionary<int, int> GroupEntityIdByMemberEntityId { get; }

	public ReadOnly.Dictionary<int, LocationContainerDescription> ContainersByEntityId { get; }

	public ReadOnly.Dictionary<int, LocationDoorDescription> DoorsByEntityId { get; }

	public ReadOnly.Dictionary<int, BreakableColliderSetDescription> BreakableColliderSetsByEntityId { get; }

	public ReadOnly.Dictionary<int, LocationMetalDetectorDescription> MetalDetectorsByEntityId { get; }

	public ReadOnly.Dictionary<int, LocationHideObjectDescription> HideObjectsByEntityId { get; }

	public ReadOnly.Dictionary<int, LocationCargoSellerDescription> CargoSellersByEntityId { get; }

	public ReadOnly.Dictionary<int, LocationBollardDescription> BollardsByKinematicObjectEntityId { get; }

	public ReadOnly.Dictionary<int, KinematicObjectsControllerEntityDescription> KinematicObjectsControllersByEntityId { get; }

	public ReadOnly.Dictionary<int, string> SettlementDatabaseIdsByKinematicObjectsControllerEntityId { get; }

	public ReadOnly.Dictionary<int, LocationCargoExchangerDescription> CargoExchangersByEntityId { get; }

	public ReadOnly.Dictionary<int, LocationBankManagerDescription> BankManagersByEntityId { get; }

	public ReadOnly.Dictionary<ClanConquestObjectTypeDescription, LocationClanBattleConquestObjectDescription> ClanConquestObjectsByType { get; }

	public ReadOnly.Dictionary<LocationVigilantNpcDescription, LocationNpcDescription> LocationNpcsByVigilantNpc { get; }

	public ReadOnly.Dictionary<int, LocationTattooUnlockDescription> TattooUnlockDescriptionsByEntityId { get; }

	public ReadOnly.Dictionary<int, LocationEventCargoSpawnPointDescription> LocationEventCargosByEntityId { get; }

	public ReadOnly.Dictionary<CargoDescription, List<LocationEventCargoSpawnPointDescription>> LocationEventCargosByCargo { get; }

	public ReadOnly.Dictionary<int, LocationCashLootNodeDescription> CashLootNodesByEntityId { get; }

	public ReadOnly.Dictionary<int, LocationPointOfInterestDescription> PointsOfInterestByEntityId { get; }

	public ReadOnly.Dictionary<int, HoldingCellEntityDescription> HoldingCellsByEntityId { get; }

	public ReadOnly.Dictionary<int, LocationBuyerDescription> BuyersByEntityId { get; }

	public ReadOnly.Dictionary<int, LocationBuyerDescription> BuyersByCashLootNodeEntityId { get; }

	public ReadOnly.Dictionary<int, LocationRouletteDescription> RoulettesByEntityId { get; }

	public ReadOnly.Dictionary<int, LocationDefenseBlockDescription> DefenseBlocksByEntityId { get; }

	public ReadOnly.Dictionary<int, string> SettlementDatabaseIdsByDefenseBlockEntityId { get; }

	public ReadOnly.Dictionary<int, LocationLootNodeDescription> LootNodesByEntityId { get; }

	public ReadOnly.Dictionary<int, StaticLootObjectDescription> StaticLootObjectsByEntityId { get; }

	public ReadOnly.Dictionary<int, RandomLootObjectDescription> RandomLootObjectsByEntityId { get; }

	public ReadOnly.Dictionary<int, LocationNpcDescription> AllNpcs { get; }

	public IReadOnlyList<LocationContainerDescription> EventContainers { get; }

	public IEnumerable<ClanConquestObjectTypeDescription> ConquestObjectTypes => null;

	public bool HasLootableObjectGroups { get; }

	public bool HasAnyLootNodes { get; }

	public bool HasAnyLootObjects { get; }

	public ReadOnlyEnum<LocationReplicationGroupDescription> ReplicationGroups { get; }

	public ReadOnly.Dictionary<int, LocationReplicationGroupDescription> ReplicationGroupsByEntityIds { get; }

	public ReadOnly.Dictionary<int, int> ReplicationGroupEntityIdByMemberEntityId { get; }

	public ComputedLocationDescription(LocationDescription location)
	{
	}
}
