using System.Collections.Generic;
using Models.Models.CargoChargeWorkbench;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References;
using Models.References.Builder;
using Models.Utils.Data.Colliders;

namespace Models.Models.CargoChargeWorkbenchInitialize
{
	public class CargoChargeWorkbenchInitializeModel
	{
		private readonly CargoChargeWorkbenchModel _model;

		private readonly PlotSlotDescription _plotSlotDescription;

		private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds;

		private readonly CollidersIdData _collidersIdData;

		public CargoChargeWorkbenchInitializeModel(CargoChargeWorkbenchModel model, PlotSlotDescription plotSlotDescription, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData)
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
