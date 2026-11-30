using System.Collections.Generic;
using ClientCore.Replication.LocationDescriptionEntitiesDataModel;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Data.HoldingCell;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.RegionUserSettlement;
using Models.Models.WorldEntities;
using Models.References;
using Models.References.Location;
using Models.References.Realm;

namespace Game.Battle.EntityModel
{
	public class LocationDescriptionEntitiesModel
	{
		private readonly LocationDescription _locationDescription;

		private readonly SectorDescription _sectorDescription;

		private readonly BattleModeDescription _battleMode;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly RegionUserSettlementModel _settlementModel;

		private readonly Dictionary<int, IEntityModel> _models;

		public LocationDescriptionEntitiesModel(ILocationDescriptionEntitiesDataModel dataModel, LocationDescription locationDescription, SectorDescription sectorDescription, BattleModeDescription battleMode, WorldEntitiesModel worldEntitiesModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, RegionUserSettlementModel settlementModel)
		{
		}

		private void CreateLocationReplicationGroup(LocationReplicationGroupData data)
		{
		}

		private void CreateContainer(int entityId, ContainerData data)
		{
		}

		private void CreateBuilding(int entityId, BuildingData data)
		{
		}

		private void CreateDoor(int entityId, LocationDoorData data)
		{
		}

		private void CreateBreakableColliderSet(int entityId, BreakableColliderSetData data)
		{
		}

		private void CreateLocationKinematicObjectsController(int entityId, KinematicObjectsControllerData data)
		{
		}

		private void CreateHoldingCell(int entityId, HoldingCellData data)
		{
		}

		private void CreatePointOfInterest(int entityId, PointOfInterestData data)
		{
		}

		private void CreateLocationLootNode(int entityId, LootNodeData data)
		{
		}

		private void CreateLocationStaticLootObject(int entityId, IPrimitiveData<bool> data)
		{
		}

		private void CreateLocationRandomLootObject(int entityId, RandomLootObjectData data)
		{
		}

		public bool TryGet(int entityId, out IEntityModel model)
		{
			model = null;
			return false;
		}
	}
}
