using System.Collections.Generic;
using Models.Models.CargoOpenWorkbench;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.Utils.Data.Colliders;

namespace Models.Models.CargoOpenWorkbenchInitialize
{
	public class CargoOpenWorkbenchInitializeModel
	{
		private readonly CargoOpenWorkbenchModel _model;

		private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds;

		private readonly CollidersIdData _collidersIdData;

		public CargoOpenWorkbenchInitializeModel(CargoOpenWorkbenchModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData)
		{
		}

		public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, OutbuildingSlotDescription outbuildingSlotDescription)
		{
		}

		private void InitializeModel(WorldEntitiesModel worldEntitiesModel, OutbuildingSlotDescription outbuildingSlotDescription)
		{
		}

		private void InitializePhysics(PhysicsSceneModel physicsSceneModel)
		{
		}
	}
}
