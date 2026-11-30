using System.Collections.Generic;
using System.Runtime.CompilerServices;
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

namespace Models.References.Location
{
	public class ComputedLocationDescription
	{
		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationAccessEntityDescription> _003CAccessEntities_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationAccessEntityDescription> _003CAccessEntitiesByLockedEntityIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<LocationAccessEntityDescription, int> _003CLockedEntityIdsByAccessEntities_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationBuildingDescription> _003CBuildingsByEntityIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationBuildingDescription> _003CBuildingsByBuildingEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationLootableObjectGroupDescription> _003CLootableObjectGroupsByEntityIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, int> _003CGroupEntityIdByMemberEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationContainerDescription> _003CContainersByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationDoorDescription> _003CDoorsByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, BreakableColliderSetDescription> _003CBreakableColliderSetsByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationMetalDetectorDescription> _003CMetalDetectorsByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationHideObjectDescription> _003CHideObjectsByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationCargoSellerDescription> _003CCargoSellersByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationBollardDescription> _003CBollardsByKinematicObjectEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, KinematicObjectsControllerEntityDescription> _003CKinematicObjectsControllersByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, string> _003CSettlementDatabaseIdsByKinematicObjectsControllerEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationCargoExchangerDescription> _003CCargoExchangersByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationBankManagerDescription> _003CBankManagersByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<ClanConquestObjectTypeDescription, LocationClanBattleConquestObjectDescription> _003CClanConquestObjectsByType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<LocationVigilantNpcDescription, LocationNpcDescription> _003CLocationNpcsByVigilantNpc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationTattooUnlockDescription> _003CTattooUnlockDescriptionsByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationEventCargoSpawnPointDescription> _003CLocationEventCargosByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<CargoDescription, List<LocationEventCargoSpawnPointDescription>> _003CLocationEventCargosByCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationCashLootNodeDescription> _003CCashLootNodesByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationPointOfInterestDescription> _003CPointsOfInterestByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, HoldingCellEntityDescription> _003CHoldingCellsByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationBuyerDescription> _003CBuyersByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationBuyerDescription> _003CBuyersByCashLootNodeEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationRouletteDescription> _003CRoulettesByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationDefenseBlockDescription> _003CDefenseBlocksByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, string> _003CSettlementDatabaseIdsByDefenseBlockEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationLootNodeDescription> _003CLootNodesByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, StaticLootObjectDescription> _003CStaticLootObjectsByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, RandomLootObjectDescription> _003CRandomLootObjectsByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationNpcDescription> _003CAllNpcs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<LocationContainerDescription> _003CEventContainers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasLootableObjectGroups_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasAnyLootNodes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasAnyLootObjects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<LocationReplicationGroupDescription> _003CReplicationGroups_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, LocationReplicationGroupDescription> _003CReplicationGroupsByEntityIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, int> _003CReplicationGroupEntityIdByMemberEntityId_003Ek__BackingField;

		public ReadOnly.Dictionary<int, LocationAccessEntityDescription> AccessEntities
		{
			[CompilerGenerated]
			get
			{
				return _003CAccessEntities_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationAccessEntityDescription> AccessEntitiesByLockedEntityIds
		{
			[CompilerGenerated]
			get
			{
				return _003CAccessEntitiesByLockedEntityIds_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<LocationAccessEntityDescription, int> LockedEntityIdsByAccessEntities
		{
			[CompilerGenerated]
			get
			{
				return _003CLockedEntityIdsByAccessEntities_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationBuildingDescription> BuildingsByEntityIds
		{
			[CompilerGenerated]
			get
			{
				return _003CBuildingsByEntityIds_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationBuildingDescription> BuildingsByBuildingEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CBuildingsByBuildingEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationLootableObjectGroupDescription> LootableObjectGroupsByEntityIds
		{
			[CompilerGenerated]
			get
			{
				return _003CLootableObjectGroupsByEntityIds_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, int> GroupEntityIdByMemberEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CGroupEntityIdByMemberEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationContainerDescription> ContainersByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CContainersByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationDoorDescription> DoorsByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorsByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, BreakableColliderSetDescription> BreakableColliderSetsByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakableColliderSetsByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationMetalDetectorDescription> MetalDetectorsByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CMetalDetectorsByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationHideObjectDescription> HideObjectsByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CHideObjectsByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationCargoSellerDescription> CargoSellersByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoSellersByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationBollardDescription> BollardsByKinematicObjectEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CBollardsByKinematicObjectEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, KinematicObjectsControllerEntityDescription> KinematicObjectsControllersByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CKinematicObjectsControllersByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, string> SettlementDatabaseIdsByKinematicObjectsControllerEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementDatabaseIdsByKinematicObjectsControllerEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationCargoExchangerDescription> CargoExchangersByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangersByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationBankManagerDescription> BankManagersByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CBankManagersByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<ClanConquestObjectTypeDescription, LocationClanBattleConquestObjectDescription> ClanConquestObjectsByType
		{
			[CompilerGenerated]
			get
			{
				return _003CClanConquestObjectsByType_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<LocationVigilantNpcDescription, LocationNpcDescription> LocationNpcsByVigilantNpc
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationNpcsByVigilantNpc_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationTattooUnlockDescription> TattooUnlockDescriptionsByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CTattooUnlockDescriptionsByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationEventCargoSpawnPointDescription> LocationEventCargosByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationEventCargosByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<CargoDescription, List<LocationEventCargoSpawnPointDescription>> LocationEventCargosByCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationEventCargosByCargo_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationCashLootNodeDescription> CashLootNodesByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CCashLootNodesByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationPointOfInterestDescription> PointsOfInterestByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CPointsOfInterestByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, HoldingCellEntityDescription> HoldingCellsByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CHoldingCellsByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationBuyerDescription> BuyersByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyersByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationBuyerDescription> BuyersByCashLootNodeEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyersByCashLootNodeEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationRouletteDescription> RoulettesByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CRoulettesByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationDefenseBlockDescription> DefenseBlocksByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlocksByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, string> SettlementDatabaseIdsByDefenseBlockEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementDatabaseIdsByDefenseBlockEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationLootNodeDescription> LootNodesByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNodesByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, StaticLootObjectDescription> StaticLootObjectsByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CStaticLootObjectsByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, RandomLootObjectDescription> RandomLootObjectsByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CRandomLootObjectsByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, LocationNpcDescription> AllNpcs
		{
			[CompilerGenerated]
			get
			{
				return _003CAllNpcs_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationContainerDescription> EventContainers
		{
			[CompilerGenerated]
			get
			{
				return _003CEventContainers_003Ek__BackingField;
			}
		}

		public IEnumerable<ClanConquestObjectTypeDescription> ConquestObjectTypes
		{
			get
			{
				return null;
			}
		}

		public bool HasLootableObjectGroups
		{
			[CompilerGenerated]
			get
			{
				return _003CHasLootableObjectGroups_003Ek__BackingField;
			}
		}

		public bool HasAnyLootNodes
		{
			[CompilerGenerated]
			get
			{
				return _003CHasAnyLootNodes_003Ek__BackingField;
			}
		}

		public bool HasAnyLootObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CHasAnyLootObjects_003Ek__BackingField;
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

		public ReadOnly.Dictionary<int, LocationReplicationGroupDescription> ReplicationGroupsByEntityIds
		{
			[CompilerGenerated]
			get
			{
				return _003CReplicationGroupsByEntityIds_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<int, int> ReplicationGroupEntityIdByMemberEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CReplicationGroupEntityIdByMemberEntityId_003Ek__BackingField;
			}
		}

		public ComputedLocationDescription(LocationDescription location)
		{
		}
	}
}
